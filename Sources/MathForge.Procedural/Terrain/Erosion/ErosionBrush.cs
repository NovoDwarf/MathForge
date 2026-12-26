using System.Collections.Immutable;
using MathForge.Fields;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Terrain.Erosion;

internal sealed class ErosionBrush
{
	private readonly record struct Sample(int X, int Y, float Weight);
	
	private readonly ImmutableArray<Sample> _samples;
	private readonly float _weightSum;

	public ErosionBrush(int radius)
	{
		MathGuard.ThrowIfNegativeOrZero(radius);

		Radius = radius;

		var samples = ImmutableArray.CreateBuilder<Sample>();
		var weightSum = 0f;
		var radiusSquared = radius * radius;

		for (var y = -radius; y <= radius; y++)
		for (var x = -radius; x <= radius; x++)
		{
			var distanceSquared = x * x + y * y;

			if (distanceSquared >= radiusSquared)
				continue;

			var weight = radius - MathF.Sqrt(distanceSquared);

			samples.Add(new Sample(x, y, weight));

			weightSum += weight;
		}

		_samples = samples.ToImmutable();
		_weightSum = weightSum;
	}
	
	public int Radius { get; }
	
	public float Apply(Field<float> map, int centerX, int centerY, float amount)
	{
		if (NumericUtils.LessThanOrEqual(amount, 0f))
			return 0f;

		var weightSum = IsInterior(map, centerX, centerY)
			? _weightSum
			: CalculateWeightSum(map, centerX, centerY);

		if (NumericUtils.LessThanOrEqual(weightSum, 0f))
			return 0f;

		var scale = amount / weightSum;
		var removedTotal = 0f;

		foreach (var sample in _samples)
		{
			var x = centerX + sample.X;
			var y = centerY + sample.Y;

			if ((uint)x >= (uint)map.Width || (uint)y >= (uint)map.Height)
				continue;

			ref var height = ref map[x, y];

			var requested = sample.Weight * scale;
			var removed = MathF.Min(MathF.Max(0f, height), requested);

			height -= removed;
			removedTotal += removed;
		}

		return removedTotal;
	}

	private bool IsInterior(Field<float> map, int x, int y) 
		=> x >= Radius && y >= Radius &&
		   x < map.Width - Radius && y < map.Height - Radius;

	private float CalculateWeightSum(Field<float> map, int centerX, int centerY)
	{
		var sum = 0f;

		foreach (var sample in _samples)
		{
			var x = centerX + sample.X;
			var y = centerY + sample.Y;

			if ((uint)x >= (uint)map.Width || (uint)y >= (uint)map.Height)
				continue;

			sum += sample.Weight;
		}

		return sum;
	} 
}