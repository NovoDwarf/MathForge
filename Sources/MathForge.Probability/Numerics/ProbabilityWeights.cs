using System.Numerics;
using MathForge.Numerics.Summation;

namespace MathForge.Numerics;

public static class ProbabilityWeights
{
	public static T[] Normalize<T>(ReadOnlySpan<T> weights) where T : IFloatingPointIeee754<T>
	{
		if (weights.IsEmpty)
		{
			throw new ArgumentException("Weights cannot be empty.", nameof(weights));
		}

		var maximum = T.Zero;

		foreach (var weight in weights)
		{
			if (!T.IsFinite(weight) || weight < T.Zero)
			{
				throw new ArgumentOutOfRangeException(nameof(weights), "Weights must be finite and non-negative.");
			}

			maximum = T.Max(maximum, weight);
		}

		if (maximum == T.Zero)
		{
			throw new ArgumentException("At least one weight must be positive.", nameof(weights));
		}

		var result = new T[weights.Length];
		var sum = new CompensatedSum<T>();

		for (var i = 0; i < weights.Length; i++)
		{
			result[i] = weights[i] / maximum;

			sum.Add(result[i]);
		}

		var total = sum.Value;

		if (!T.IsFinite(total))
			throw new OverflowException("The scaled weight sum is not representable.");

		for (var i = 0; i < result.Length; i++)
			result[i] /= total;

		return result;
	}
}