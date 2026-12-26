using MathForge.Fields;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Terrain.Erosion;

/// <summary>Models shoreline modification and produces elevation, depth and beach information.</summary>
public static class CoastalErosion
{
	private const float FlatEpsilon = 0.0001f;
	private const float MinimumOceanCoverage = 0.08f;

	/// <summary>Computes the shoreline-adjusted values for a single location.</summary>
	public static CoastalErosionSample EvaluatePoint(float source, CoastalErosionSettings settings)
	{
		settings.Validate();
        MathGuard.ThrowIfNotFinite(source, MathGuardExceptionKind.OutOfRangeDefault, nameof(source), null);
        source = Math.Clamp(source, 0f, 1f);

		var ocean = OceanCoverage(source, settings.WaterLevel);
		var beach = BeachMask(source, settings.WaterLevel, settings.BeachSize, settings.InlandInfluence);
		var elevation = ErodeHeight(source, settings.WaterLevel, settings.InlandInfluence, ocean, beach);
		var waterDepth = WaterDepth(elevation, settings.WaterLevel, settings.BeachSize, ocean);

		return new CoastalErosionSample(elevation, waterDepth, beach);
	}

	/// <summary>Applies the shoreline model across the source elevation grid.</summary>
	public static void EvaluateField(
		Field<float> source,
		Field<float> destination,
		CoastalErosionSettings settings,
		CoastalErosionOutput output,
		CancellationToken cancellationToken = default)
	{
		MathGuard.ThrowIfNull(source);
		MathGuard.ThrowIfNull(destination);
		settings.Validate();
        MathGuard.ThrowIfNotDefined(output, MathGuardExceptionKind.OutOfRangeDefault, nameof(output), null);
        MathGuard.ThrowIfDimensionsMismatch((destination.Width, destination.Height), (source.Width, source.Height), nameof(destination), "Field dimensions must match.");
        MathGuard.ThrowIfSameReference(source, destination, nameof(destination), "Source and destination must be different fields.");

        cancellationToken.ThrowIfCancellationRequested();
		TerrainValidation.RequireFinite(source, cancellationToken);

		using var oceanMask = new Field<float>(source.Width, source.Height);

		BuildOceanMask(source, oceanMask, settings.WaterLevel, cancellationToken);

		if (output == CoastalErosionOutput.Beach)
		{
			BuildBeachMask(source, oceanMask, destination, settings, cancellationToken);
			return;
		}

		using var beachMask = new Field<float>(source.Width, source.Height);

		BuildBeachMask(source, oceanMask, beachMask, settings, cancellationToken);
		BuildErodedTerrain(source, oceanMask, beachMask, destination, settings, cancellationToken);
		
		switch (output)
		{
			case CoastalErosionOutput.Elevation: return;
			case CoastalErosionOutput.WaterDepth: BuildWaterDepth(destination, oceanMask, settings, cancellationToken); return;
			default: throw new ArgumentOutOfRangeException(nameof(output));
		}
	}

	private static void BuildErodedTerrain(
		Field<float> source,
		Field<float> oceanMask,
		Field<float> beachMask,
		Field<float> destination,
		CoastalErosionSettings settings,
		CancellationToken cancellationToken)
	{
		for (var y = 0; y < source.Height; y++)
		{
			cancellationToken.ThrowIfCancellationRequested();

			var sourceRow = source.GetRowSpan(y);
			var oceanRow = oceanMask.GetRowSpan(y);
			var beachRow = beachMask.GetRowSpan(y);
			var targetRow = destination.GetRowSpan(y);

			for (var x = 0; x < source.Width; x++)
			{
				targetRow[x] = ErodeHeight(
					Math.Clamp(sourceRow[x], 0f, 1f),
					settings.WaterLevel,
					settings.InlandInfluence,
					oceanRow[x],
					beachRow[x]);
			}
		}

		if (settings.UnderwaterSmoothing == 0)
			return;

		using var buffer = new Field<float>(source.Width, source.Height);

		var current = destination;
		var next = buffer;

		for (var i = 0; i < settings.UnderwaterSmoothing; i++)
		{
			SmoothUnderwater(current, oceanMask, next, settings.WaterLevel, cancellationToken);
			(current, next) = (next, current);
		}

		if (!ReferenceEquals(current, destination))
			current.AsReadOnlySpan().CopyTo(destination.AsSpan());
	}

	private static void SmoothUnderwater(
		Field<float> source,
		Field<float> oceanMask,
		Field<float> destination,
		float level,
		CancellationToken cancellationToken)
	{
		var width = source.Width;
		var height = source.Height;

		for (var y = 0; y < height; y++)
		{
			cancellationToken.ThrowIfCancellationRequested();

			var sourceRow = source.GetRowSpan(y);
			var oceanRow = oceanMask.GetRowSpan(y);
			var targetRow = destination.GetRowSpan(y);

			for (var x = 0; x < width; x++)
			{
				var center = sourceRow[x];
				var mask = oceanRow[x];

				if (NumericUtils.LessThanOrEqual(mask, 0f))
				{
					targetRow[x] = center;
					continue;
				}

				var sum = center;

				for (var dy = -1; dy <= 1; dy++)
				{
					var ny = Math.Clamp(y + dy, 0, height - 1);
					var row = source.GetRowSpan(ny);

					for (var dx = -1; dx <= 1; dx++)
					{
						if (dx == 0 && dy == 0)
							continue;

						var nx = Math.Clamp(x + dx, 0, width - 1);

						sum += row[nx];
					}
				}

				var target = MathF.Min(level, sum / 9f);

				targetRow[x] = Math.Clamp(float.Lerp(center, target, mask), 0f, 1f);
			}
		}
	}

	private static void BuildWaterDepth(
		Field<float> elevation,
		Field<float> oceanMask,
		CoastalErosionSettings settings,
		CancellationToken cancellationToken)
	{
		for (var y = 0; y < elevation.Height; y++)
		{
			cancellationToken.ThrowIfCancellationRequested();

			var row = elevation.GetRowSpan(y);
			var oceanRow = oceanMask.GetRowSpan(y);

			for (var x = 0; x < row.Length; x++) 
				row[x] = WaterDepth(row[x], settings.WaterLevel, settings.BeachSize, oceanRow[x]);
		}
	}

	private static void BuildOceanMask(
		Field<float> source,
		Field<float> destination,
		float level,
		CancellationToken cancellationToken)
	{
		var width = source.Width;
		var height = source.Height;

		var queue = new Queue<int>();

		destination.Clear();

		for (var x = 0; x < width; x++)
		{
			cancellationToken.ThrowIfCancellationRequested();

			TryEnqueue(x, 0);
			TryEnqueue(x, height - 1);
		}

		for (var y = 1; y < height - 1; y++)
		{
			cancellationToken.ThrowIfCancellationRequested();

			TryEnqueue(0, y);
			TryEnqueue(width - 1, y);
		}

		while (queue.TryDequeue(out var index))
		{
			cancellationToken.ThrowIfCancellationRequested();

			var x = index % width;
			var y = index / width;

			for (var dy = -1; dy <= 1; dy++)
			for (var dx = -1; dx <= 1; dx++)
			{
				if (dx == 0 && dy == 0)
					continue;

				var nx = x + dx;
				var ny = y + dy;

				if ((uint)nx >= (uint)width || (uint)ny >= (uint)height)
					continue;

				TryEnqueue(nx, ny);
			}
		}

		return;

		void TryEnqueue(int x, int y)
		{
			var index = y * width + x;

			if (NumericUtils.GreaterThan(destination[index], 0f))
				return;

			var coverage = OceanCoverage(source[index], level);

			if (NumericUtils.LessThanOrEqual(coverage, 0f))
				return;

			destination[index] = coverage;
			queue.Enqueue(index);
		}
	}

	private static void BuildBeachMask(
		Field<float> source,
		Field<float> oceanMask,
		Field<float> destination,
		CoastalErosionSettings settings,
		CancellationToken cancellationToken)
	{
		var width = source.Width;
		var height = source.Height;

		var maxDistance = Math.Max(2, (int)MathF.Ceiling(settings.BeachSize * (0.75f + settings.InlandInfluence * 2.5f) * Math.Max(width, height)));

		using var distances = new Field<int>(width, height);

		distances.Fill(-1);
		destination.Clear();

		var queue = new Queue<int>();

		for (var y = 0; y < height; y++)
		{
			cancellationToken.ThrowIfCancellationRequested();

			for (var x = 0; x < width; x++)
			{
				if (NumericUtils.GreaterThan(oceanMask[x, y], 0f) || !TouchesOcean(oceanMask, x, y))
					continue;

				var index = y * width + x;

				distances[index] = 0;
				queue.Enqueue(index);
			}
		}

		while (queue.TryDequeue(out var index))
		{
			cancellationToken.ThrowIfCancellationRequested();

			var distance = distances[index];
		
			var distanceMask = 1f - distance / (float)maxDistance;
			var heightMask = BeachMask(source[index], settings.WaterLevel, settings.BeachSize, settings.InlandInfluence);

			destination[index] = Smooth01(distanceMask * heightMask);

			if (distance >= maxDistance)
				continue;

			var x = index % width;
			var y = index / width;

			for (var dy = -1; dy <= 1; dy++)
			for (var dx = -1; dx <= 1; dx++)
			{
				if (dx == 0 && dy == 0)
					continue;

				var nx = x + dx;
				var ny = y + dy;

				if ((uint)nx >= (uint)width || (uint)ny >= (uint)height)
					continue;

				var next = ny * width + nx;

				if (distances[next] >= 0 || NumericUtils.GreaterThan(oceanMask[next], 0f))
					continue;

				distances[next] = distance + 1;
				queue.Enqueue(next);
			}
		}
	}

	private static bool TouchesOcean(Field<float> oceanMask, int x, int y)
	{
		for (var dy = -1; dy <= 1; dy++)
		for (var dx = -1; dx <= 1; dx++)
		{
			if (dx == 0 && dy == 0)
				continue;

			var nx = x + dx;
			var ny = y + dy;

			if ((uint)nx >= (uint)oceanMask.Width || (uint)ny >= (uint)oceanMask.Height)
				continue;

			if (NumericUtils.GreaterThan(oceanMask[nx, ny], 0f))
				return true;
		}

		return false;
	}

	private static float OceanCoverage(float height, float level)
	{
		if (!float.IsFinite(height) || NumericUtils.GreaterThan(height, level + FlatEpsilon))
			return 0f;

		return Math.Clamp((level - height) / MathF.Max(level, 0.001f), MinimumOceanCoverage, 1f);
	}

	private static float ErodeHeight(
		float height,
		float level,
		float inland,
		float ocean,
		float beach)
	{
		if (NumericUtils.GreaterThan(ocean, 0f))
		{
			var depth = MathF.Max(0f, level - height);
			var shelf = level - depth * 0.28f;

			return Math.Clamp(float.Lerp(height, shelf, ocean), 0f, 1f);
		}

		if (NumericUtils.LessThanOrEqual(beach, 0f))
			return height;

		var signed = MathF.Max(0f, height - level);
		var target = level + signed * (1f - (0.45f + inland * 0.35f));

		return Math.Clamp(float.Lerp(height, target, beach), 0f, 1f);
	}

	private static float WaterDepth(float height, float level, float beach, float ocean)
	{
		return NumericUtils.LessThanOrEqual(ocean, 0f)
			? 0f
			: Math.Clamp((level - height) / MathF.Max(beach, 0.001f) * ocean, 0f, 1f);
	}

	private static float BeachMask(float height, float level, float beach, float inland)
	{
		if (NumericUtils.AreEqual(beach, 0f))
			return 0f;
		
		var aboveRange = MathF.Max(Floats<float>.MinPositive, beach * (0.35f + inland * 1.65f));
		var distance = NumericUtils.GreaterThanOrEqual(height, level)
			? (height - level) / aboveRange
			: (level - height) / beach;

		return Smooth01(1f - distance);
	}

	private static float Smooth01(float value)
	{
		value = Math.Clamp(value, 0f, 1f);
		return value * value * (3f - 2f * value);
	}
}