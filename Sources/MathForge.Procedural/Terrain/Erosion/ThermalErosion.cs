using MathForge.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Fields;

namespace MathForge.Terrain.Erosion;

/// <summary>Redistributes terrain material when the slope exceeds the talus threshold.</summary>
public static class ThermalErosion
{
	private static readonly (int X, int Y)[] Neighbors =
	[
		(-1,  0),
		( 1,  0),
		( 0, -1),
		( 0,  1),
		(-1, -1),
		( 1, -1),
		(-1,  1),
		( 1,  1)
	];

	/// <summary>Simulates the configured erosion steps on the supplied height field.</summary>
	public static void Apply(Field<float> map, ThermalErosionSettings settings, CancellationToken cancellationToken = default)
	{
		MathGuard.ThrowIfNull(map);
		MathGuard.ThrowIfNull(settings);

		settings.Validate();

		cancellationToken.ThrowIfCancellationRequested();

		if (settings.Iterations == 0 || NumericUtils.AreEqual(settings.Strength, 0f))
			return;

		TerrainValidation.RequireFinite(map, cancellationToken);
		var transferFactor = settings.Strength * 0.5f;

		for (var iteration = 0; iteration < settings.Iterations; iteration++)
		{
			cancellationToken.ThrowIfCancellationRequested();

			var changed = ApplyIteration(map, settings.Talus, transferFactor, cancellationToken);

			if (!changed)
				break;
		}
	}

	private static bool ApplyIteration(Field<float> map, float talus, float transferFactor, CancellationToken cancellationToken)
	{
		var width = map.Width;
		var height = map.Height;

		var values = map.AsSpan();

		var changed = false;

		for (var y = 0; y < height; y++)
		{
			cancellationToken.ThrowIfCancellationRequested();

			var offset = y * width;

			for (var x = 0; x < width; x++)
			{
				var index = offset + x;
				var elevation = values[index];

				var target = -1;
				var maxDifference = (double)talus;

				foreach (var (dx, dy) in Neighbors)
				{
					var nx = x + dx;
					var ny = y + dy;

					if ((uint)nx >= (uint)width || (uint)ny >= (uint)height)
						continue;

					var neighborIndex = ny * width + nx;
					var difference = (double)elevation - values[neighborIndex];

					if (NumericUtils.LessThanOrEqual(difference, maxDifference))
						continue;

					maxDifference = difference;
					target = neighborIndex;
				}

				if (target < 0)
					continue;

				var amount = (float)((maxDifference - talus) * transferFactor);

				if (NumericUtils.LessThanOrEqual(amount, 0f))
					continue;

				var targetElevation = values[target];

				var newElevation = elevation - amount;
				var newTargetElevation = targetElevation + amount;

				if (NumericUtils.AreEqual(newElevation, elevation) && NumericUtils.AreEqual(newTargetElevation, targetElevation))
					continue;

				values[index] = newElevation;
				values[target] = newTargetElevation;

				changed = true;
			}
		}

		return changed;
	}
}