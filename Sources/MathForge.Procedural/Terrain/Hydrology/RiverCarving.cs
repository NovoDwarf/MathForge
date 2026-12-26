using MathForge.Fields;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Terrain.Hydrology;

/// <summary>Lowers terrain along channels identified from flow accumulation.</summary>
public static class RiverCarving
{
	private const float CenterWeight = 2.4f;
	private const float OrthogonalWeight = 1f;
	private const float DiagonalWeight = 0.75f;

	private const float TotalWeight = CenterWeight + 4f * OrthogonalWeight + 4f * DiagonalWeight;

	private const float OrthogonalSpread = 0.92f;
	private const float DiagonalSpread = 0.78f;

	/// <summary>Computes the modified elevation and water fields from the supplied terrain.</summary>
	public static void Evaluate(
		Field<float> source,
		Field<float> destination,
		RiverSettings settings,
		RiverOutput output,
		CancellationToken cancellationToken = default)
	{
		MathGuard.ThrowIfNull(source);
		MathGuard.ThrowIfNull(destination);

		settings.Validate();

        MathGuard.ThrowIfNotDefined(output, MathGuardExceptionKind.OutOfRangeDefault, nameof(output), null);
        MathGuard.ThrowIfDimensionsMismatch((destination.Width, destination.Height), (source.Width, source.Height), nameof(destination), "Field dimensions must match.");
        MathGuard.ThrowIfSameReference(source, destination, nameof(destination), "Source and destination must be different fields.");

        cancellationToken.ThrowIfCancellationRequested();

		if (output == RiverOutput.Elevation && NumericUtils.AreEqual(settings.Depth, 0f))
		{
			TerrainValidation.RequireFinite(source, cancellationToken);
			destination.CopyFrom(source);
			return;
		}

		using var rawMask = new Field<float>(source.Width, source.Height);

		FlowAccumulation.Compute(source, rawMask, cancellationToken);

		BuildRawMask(rawMask, settings.FlowThreshold, cancellationToken);
		BuildOutput(source, rawMask, destination, settings, output, cancellationToken);
	}

	private static void BuildRawMask(Field<float> flow, float threshold, CancellationToken cancellationToken)
	{
		var maxFlow = 1f;

		for (var y = 0; y < flow.Height; y++)
		{
			cancellationToken.ThrowIfCancellationRequested();

			var row = flow.GetRowSpan(y);

			foreach (var value in row)
				maxFlow = MathF.Max(maxFlow, value);
		}

		var inverseMax = 1f / maxFlow;

		for (var y = 0; y < flow.Height; y++)
		{
			cancellationToken.ThrowIfCancellationRequested();

			var row = flow.GetRowSpan(y);

			for (var x = 0; x < row.Length; x++) 
				row[x] = ComputeRiverStrength(row[x] * inverseMax, threshold);
		}
	}

	private static float ComputeRiverStrength(float normalizedFlow, float threshold)
	{
		if (NumericUtils.LessThan(normalizedFlow, threshold))
			return 0f;

		if (NumericUtils.GreaterThanOrEqual(threshold, 1f))
			return NumericUtils.GreaterThanOrEqual(normalizedFlow, 1f) ? 1f : 0f;

		var strength = Math.Clamp((normalizedFlow - threshold) / (1f - threshold), 0f, 1f);

		return MathF.Sqrt(strength);
	}

	private static void BuildOutput(
		Field<float> source,
		Field<float> rawMask,
		Field<float> destination,
		RiverSettings settings,
		RiverOutput output,
		CancellationToken cancellationToken)
	{
		var spread = 0.18f + settings.Smoothness * 0.30f;

		for (var y = 0; y < source.Height; y++)
		{
			cancellationToken.ThrowIfCancellationRequested();

			var sourceRow = source.GetRowSpan(y);
			var rawRow = rawMask.GetRowSpan(y);
			var targetRow = destination.GetRowSpan(y);

			for (var x = 0; x < source.Width; x++)
			{
				var strength = SampleSoftenedMask(
					rawMask, x, y, spread);

				if (output == RiverOutput.WaterMask)
				{
					targetRow[x] = strength;
					continue;
				}

				if (NumericUtils.LessThanOrEqual(strength, 0f))
				{
					targetRow[x] = sourceRow[x];
					continue;
				}

				var carveStrength = MathF.Max(rawRow[x], strength * 0.88f);
				var carveAmount = carveStrength * settings.Depth * (1f - settings.Smoothness * (1f - carveStrength));

				targetRow[x] = Math.Clamp(sourceRow[x] - carveAmount, 0f, 1f);
			}
		}
	}

	private static float SampleSoftenedMask(Field<float> source, int x, int y, float spread)
	{
		var center = source[x, y];

		var weighted = center * CenterWeight;
		var strongest = center;

		for (var dy = -1; dy <= 1; dy++)
		{
			var ny = Math.Clamp(y + dy, 0, source.Height - 1);
			var row = source.GetRowSpan(ny);

			for (var dx = -1; dx <= 1; dx++)
			{
				if (dx == 0 && dy == 0)
					continue;

				var nx = Math.Clamp(x + dx, 0, source.Width - 1);

				var neighbor = row[nx];
				var orthogonal = dx == 0 || dy == 0;

				weighted += neighbor * (orthogonal ? OrthogonalWeight : DiagonalWeight);
				strongest = MathF.Max(strongest, neighbor * (orthogonal ? OrthogonalSpread : DiagonalSpread));
			}
		}

		var averaged = weighted / TotalWeight;

		return Math.Clamp(float.Lerp(strongest, averaged, spread), 0f, 1f);
	}
}