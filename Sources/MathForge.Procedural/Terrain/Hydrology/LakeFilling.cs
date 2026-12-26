using MathForge.Fields.Connectivity;
using System.Collections;
using MathForge.Fields;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Terrain.Hydrology;

/// <summary>Computes filled terrain elevations and the depth of water retained in depressions.</summary>
public static class LakeFilling
{
	private const float MinimumDepthScale = 0.001f;

	/// <summary>Computes the modified elevation and water fields from the supplied terrain.</summary>
	public static void Evaluate(
		Field<float> source,
		Field<float> destination,
		float level,
		float blend,
		LakeOutput output,
		CancellationToken cancellationToken = default)
	{
		MathGuard.ThrowIfNull(source);
		MathGuard.ThrowIfNull(destination);

        MathGuard.ThrowIfNotProbability(level);
        MathGuard.ThrowIfNotProbability(blend);

        MathGuard.ThrowIfNotDefined(output);
        MathGuard.ThrowIfDimensionsMismatch((destination.Width, destination.Height), (source.Width, source.Height), nameof(destination), "Field dimensions must match.");
        MathGuard.ThrowIfSameReference(source, destination, nameof(destination), "Source and destination must be different fields.");

        cancellationToken.ThrowIfCancellationRequested();

		TerrainValidation.RequireFinite(source, cancellationToken);
		
		var open = NumericUtils.AreEqual(level, 0f) || (output == LakeOutput.Elevation && NumericUtils.AreEqual(blend, 0f))
			? null
			: BoundaryFloodFill.Collect(
				source,
				value => float.IsFinite(value) && NumericUtils.LessThan(value, level),
				GridConnectivity.Four,
				cancellationToken);

		switch (output)
		{
			case LakeOutput.Elevation:
				BuildElevation(source, destination, open, level, blend, cancellationToken);
				break;

			case LakeOutput.WaterDepth:
				BuildWaterDepth(source, destination, open, level, cancellationToken);
				break;
		}
	}

	private static void BuildElevation(
		Field<float> source,
		Field<float> destination,
		BitArray? open,
		float level,
		float blend,
		CancellationToken cancellationToken)
	{
		for (var y = 0; y < source.Height; y++)
		{
			cancellationToken.ThrowIfCancellationRequested();

			var input = source.GetRowSpan(y);
			var output = destination.GetRowSpan(y);

			var offset = y * source.Width;

			for (var x = 0; x < input.Length; x++)
			{
				var original = input[x];

				var elevation = IsLake(
					original, level, open, offset + x)
					? float.Lerp(original, level, blend)
					: original;

				output[x] = Math.Clamp(elevation, 0f, 1f);
			}
		}
	}

	private static void BuildWaterDepth(
		Field<float> source,
		Field<float> destination,
		BitArray? open,
		float level,
		CancellationToken cancellationToken)
	{
		if (open is null)
		{
			destination.Clear();
			return;
		}

		var inverseScale = 1f / MathF.Max(
			level, MinimumDepthScale);

		for (var y = 0; y < source.Height; y++)
		{
			cancellationToken.ThrowIfCancellationRequested();

			var input = source.GetRowSpan(y);
			var output = destination.GetRowSpan(y);

			var offset = y * source.Width;

			for (var x = 0; x < input.Length; x++)
			{
				var original = input[x];

				output[x] = IsLake(original, level, open, offset + x)
					? Math.Clamp((level - original) * inverseScale, 0f, 1f)
					: 0f;
			}
		}
	}

	private static bool IsLake(float elevation, float level, BitArray? open, int index)
		=> open is not null && float.IsFinite(elevation) && NumericUtils.LessThan(elevation, level) && !open[index];
}