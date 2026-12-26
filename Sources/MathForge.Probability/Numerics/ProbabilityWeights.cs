using System.Numerics;
using MathForge.Numerics.Summation;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerics;

/// <summary>Converts relative nonnegative weights into a probability vector.</summary>
public static class ProbabilityWeights
{
	/// <summary>Returns probabilities proportional to the finite nonnegative weights. At least one weight must be positive.</summary>
	/// <typeparam name="T">Numeric type used to represent the distribution values.</typeparam>
	/// <param name="weights">Nonnegative finite weights with positive total mass.</param>
	public static T[] Normalize<T>(ReadOnlySpan<T> weights) where T : IFloatingPointIeee754<T>
	{
		Exceptions.MathGuard.ThrowIfEmpty(weights, nameof(weights), "Weights cannot be empty.");

		var maximum = T.Zero;

		foreach (var weight in weights)
		{
			MathGuard.ThrowIfNotNonNegativeFinite(weight, MathGuardExceptionKind.OutOfRange, nameof(weights), "Weights must be finite and non-negative.");

			maximum = T.Max(maximum, weight);
		}

		Exceptions.MathGuard.ThrowIfZero(maximum, Exceptions.MathGuardExceptionKind.Argument, nameof(weights), "At least one weight must be positive.");

		var result = new T[weights.Length];
		var sum = new CompensatedSum<T>();

		for (var i = 0; i < weights.Length; i++)
		{
			result[i] = weights[i] / maximum;

			sum.Add(result[i]);
		}

		var total = sum.Value;

		MathGuard.ThrowIfNotFinite(total, MathGuardExceptionKind.Overflow, null, "The scaled weight sum is not representable.");

		for (var i = 0; i < result.Length; i++)
			result[i] /= total;

		return result;
	}
}