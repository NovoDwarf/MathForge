using MathForge.Fields;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Terrain.Erosion;

/// <summary>Models erosion and deposition by moving water droplets over a height field.</summary>
public static class HydraulicErosion
{
	private readonly record struct HeightGradient(float Height, float GradientX, float GradientY);
	
	private const float MinimumDirectionLengthSquared = 0.00000001f;
	private const float MinimumWater = 0.001f;

	/// <summary>Simulates the configured erosion steps on the supplied height field.</summary>
	public static void Apply(
		Field<float> heightMap,
		HydraulicErosionSettings settings,
		int seed,
		float strength = 1f,
		CancellationToken cancellationToken = default)
	{
		MathGuard.ThrowIfNull(heightMap);
		MathGuard.ThrowIfNull(settings);

		settings.Validate();

        MathGuard.ThrowIfNotProbability(strength);

        cancellationToken.ThrowIfCancellationRequested();
		
        if (heightMap.Width < 3 || heightMap.Height < 3 || settings.Iterations == 0 || NumericUtils.AreEqual(strength, 0f))
			return;

		TerrainValidation.RequireFinite(heightMap, cancellationToken);
	
		var random = new System.Random(seed);
		var brush = new ErosionBrush(settings.ErosionRadius);

		for (var i = 0; i < settings.Iterations; i++)
		{
			cancellationToken.ThrowIfCancellationRequested();

			var x = 1f + (float)random.NextDouble() * (heightMap.Width - 3);
			var y = 1f + (float)random.NextDouble() * (heightMap.Height - 3);

			SimulateDroplet(heightMap, brush, settings, x, y, strength, cancellationToken);
		}

		Normalize(heightMap, cancellationToken);
	}

	private static void SimulateDroplet(
		Field<float> map,
		ErosionBrush brush,
		HydraulicErosionSettings settings,
		float x,
		float y,
		float strength,
		CancellationToken cancellationToken)
	{
		var directionX = 0f;
		var directionY = 0f;

		var speed = settings.InitialSpeed;
		var water = settings.InitialWater;
		var sediment = 0f;

		var inertia = settings.Inertia;
		var gradientInfluence = 1f - inertia;
		var waterRetention = 1f - settings.EvaporateSpeed;

		for (var lifetime = 0; lifetime < settings.MaxLifetime; lifetime++)
		{
			cancellationToken.ThrowIfCancellationRequested();

			var cellX = (int)x;
			var cellY = (int)y;

			var offsetX = x - cellX;
			var offsetY = y - cellY;

			var current = SampleHeightAndGradient(map, x, y);

			directionX = directionX * inertia - current.GradientX * gradientInfluence;
			directionY = directionY * inertia - current.GradientY * gradientInfluence;

			var lengthSquared = directionX * directionX + directionY * directionY;

			if (!float.IsFinite(lengthSquared) || NumericUtils.LessThanOrEqual(lengthSquared, MinimumDirectionLengthSquared)) 
				break;

			var inverseLength = 1f / MathF.Sqrt(lengthSquared);

			directionX *= inverseLength;
			directionY *= inverseLength;

			var nextX = x + directionX;
			var nextY = y + directionY;

			if (!ContainsSample(map, nextX, nextY))
				break;

			var nextHeight = SampleHeight(map, nextX, nextY);
			var deltaHeight = nextHeight - current.Height;
			var capacity = MathF.Max(-deltaHeight * speed * water * settings.SedimentCapacityFactor, settings.MinSedimentCapacity);

			if (NumericUtils.GreaterThan(sediment, capacity) || NumericUtils.GreaterThan(deltaHeight, 0f))
			{
				var amount = NumericUtils.GreaterThan(deltaHeight, 0f)
					? MathF.Min(deltaHeight, sediment)
					: (sediment - capacity) * settings.DepositSpeed;

				amount *= strength;
				sediment -= amount;

				DepositBilinear(map, cellX, cellY, offsetX, offsetY, amount);
			}
			else
			{
				var amount = MathF.Min(
					(capacity - sediment) * settings.ErodeSpeed,
					-deltaHeight);

				amount *= strength;

				if (NumericUtils.GreaterThan(amount, 0f)) 
					sediment += brush.Apply(map, cellX, cellY, amount);
			}

			speed = MathF.Sqrt(MathF.Max(0f, speed * speed - deltaHeight * settings.Gravity));
			water *= waterRetention;

			x = nextX;
			y = nextY;

			if (NumericUtils.LessThanOrEqual(water, MinimumWater))
				break;
		}
	}

	private static bool ContainsSample(Field<float> map, float x, float y)
		=> NumericUtils.GreaterThanOrEqual(x, 0f) &&
		   NumericUtils.GreaterThanOrEqual(y, 0f) &&
		   NumericUtils.LessThan(x, map.Width - 1) &&
		   NumericUtils.LessThan(y, map.Height - 1);

	private static void DepositBilinear(Field<float> map, int x, int y, float offsetX, float offsetY, float amount)
	{
		var inverseX = 1f - offsetX;
		var inverseY = 1f - offsetY;

		var top = map.GetRowSpan(y);
		var bottom = map.GetRowSpan(y + 1);

		top[x] += amount * inverseX * inverseY;
		top[x + 1] += amount * offsetX * inverseY;

		bottom[x] += amount * inverseX * offsetY;
		bottom[x + 1] += amount * offsetX * offsetY;
	}

	private static float SampleHeight(Field<float> map, float x, float y)
	{
		var cellX = (int)x;
		var cellY = (int)y;

		var offsetX = x - cellX;
		var offsetY = y - cellY;

		var top = map.GetRowSpan(cellY);
		var bottom = map.GetRowSpan(cellY + 1);

		return float.Lerp(
			float.Lerp(top[cellX], top[cellX + 1], offsetX),
			float.Lerp(bottom[cellX], bottom[cellX + 1], offsetX),
			offsetY);
	}

	private static HeightGradient SampleHeightAndGradient(Field<float> map, float x, float y)
	{
		var cellX = (int)x;
		var cellY = (int)y;

		var offsetX = x - cellX;
		var offsetY = y - cellY;

		var top = map.GetRowSpan(cellY);
		var bottom = map.GetRowSpan(cellY + 1);

		var h00 = top[cellX];
		var h10 = top[cellX + 1];
		var h01 = bottom[cellX];
		var h11 = bottom[cellX + 1];

		var height = float.Lerp(float.Lerp(h00, h10, offsetX), float.Lerp(h01, h11, offsetX), offsetY);
		var gradientX = float.Lerp(h10 - h00, h11 - h01, offsetY);
		var gradientY = float.Lerp(h01 - h00, h11 - h10, offsetX);

		return new HeightGradient(height, gradientX, gradientY);
	}

	private static void Normalize(Field<float> map, CancellationToken cancellationToken)
	{
		for (var y = 0; y < map.Height; y++)
		{
			cancellationToken.ThrowIfCancellationRequested();

			var row = map.GetRowSpan(y);

			for (var x = 0; x < row.Length; x++)
				row[x] = Math.Clamp(row[x], 0f, 1f);
		}
	}
}