using System.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Discrete.Hypergeometric;

/// <summary>
/// Provides probability and moment functions for the
/// hypergeometric distribution.
/// </summary>
public static partial class HypergeometricFunctions
{
	#region Support

	/// <summary>Calculates the lower support boundary.</summary>
	[Pure]
	public static long Minimum(long population, long successes, long draws)
	{
		ValidateParameters(population, successes, draws);
		return MinimumCore(population, successes, draws);
	}

	/// <summary>Calculates the upper support boundary.</summary>
	[Pure]
	public static long Maximum(long population, long successes, long draws)
	{
		ValidateParameters(population, successes, draws);
		return MaximumCore(successes, draws);
	}

	#endregion

	/// <summary>Calculates all modes of the distribution.</summary>
	[Pure]
	public static long[] GetModes(long population, long successes, long draws)
	{
		ValidateParameters(population, successes, draws);

		var minimum = MinimumCore(population, successes, draws);
		var maximum = MaximumCore(successes, draws);

		if (minimum == maximum)
			return [minimum];

		var numerator = ((BigInteger)draws + 1) * ((BigInteger)successes + 1);
		var denominator = (BigInteger)population + 2;
		var quotient = BigInteger.DivRem(numerator, denominator, out var remainder);
		var mode = Math.Clamp((long)quotient, minimum, maximum);

		if (remainder.IsZero && quotient == mode && mode > minimum)
			return [mode - 1, mode];

		return [mode];
	}

	#region Numerical Helpers

	private static long MinimumCore(long population, long successes, long draws)
		=> Math.Max(0L, draws - (population - successes));

	private static long MaximumCore(long successes, long draws)
		=> Math.Min(draws, successes);

	private static T MeanCore<T>(long population, long successes, long draws) where T : IFloatingPointIeee754<T>
	{
		if (population == 0)
			return T.Zero;

		return T.CreateChecked(draws) * (T.CreateChecked(successes) / T.CreateChecked(population));
	}

	#endregion

	private static void ValidateParameters(long population, long successes, long draws)
	{
		MathArgumentException.ThrowIfNegative(population);
		MathArgumentException.ThrowIfNegative(successes);
		MathArgumentException.ThrowIfNegative(draws);

		MathArgumentException.ThrowIfGreaterThan(successes, population);
		MathArgumentException.ThrowIfGreaterThan(draws, population);
	}
}
