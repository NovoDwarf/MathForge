using MathForge.Numerics.Exceptions;
using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Distributions.Univariate.Discrete.Binomial;
using MathForge.Numerical.Stability;

namespace MathForge.Distributions.Univariate.Discrete.Hypergeometric;

/// <summary>
/// Provides probability and moment functions for the
/// negative hypergeometric distribution.
/// </summary>
/// <remarks>
/// The random variable represents the number of failures
/// observed before reaching the required number of successes.
/// </remarks>
public static class NegativeHypergeometricFunctions
{
	#region Probability Functions

	/// <summary>Calculates the probability mass.</summary>
	[Pure]
	public static T ProbabilityMass<T>(long k, long successes, long failures, long requiredSuccesses) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogProbabilityMass<T>(k, successes, failures, requiredSuccesses));

	/// <summary>Calculates the logarithmic probability mass.</summary>
	[Pure]
	public static T LogProbabilityMass<T>(long k, long successes, long failures, long requiredSuccesses) where T : IFloatingPointIeee754<T>
	{
		var (alpha, beta) = GetShapes<T>(successes, failures, requiredSuccesses);
		return BetaBinomialFunctions.LogProbabilityMass(failures, k, alpha, beta);
	}

	/// <summary>Calculates the cumulative probability.</summary>
	[Pure]
	public static T CumulativeDistribution<T>(long k, long successes, long failures, long requiredSuccesses) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogCumulativeDistribution<T>(k, successes, failures, requiredSuccesses));

	/// <summary>Calculates the logarithmic cumulative probability.</summary>
	[Pure]
	public static T LogCumulativeDistribution<T>(long k, long successes, long failures, long requiredSuccesses) where T : IFloatingPointIeee754<T>
	{
		var (alpha, beta) = GetShapes<T>(successes, failures, requiredSuccesses);
		return BetaBinomialFunctions.LogCumulativeDistribution(failures, k, alpha, beta);
	}

	#endregion

	/// <summary>Calculates the quantile of the distribution.</summary>
	[Pure]
	public static long Quantile<T>(T p, long successes, long failures, long requiredSuccesses) where T : IFloatingPointIeee754<T>
	{
		var (alpha, beta) = GetShapes<T>(successes, failures, requiredSuccesses);
		return BetaBinomialFunctions.Quantile(failures, alpha, beta, p);
	}

	#region Reliability

	/// <summary>Calculates the survival probability.</summary>
	[Pure]
	public static T SurvivalFunction<T>(long k, long successes, long failures, long requiredSuccesses) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogSurvivalFunction<T>(k, successes, failures, requiredSuccesses));

	/// <summary>Calculates the logarithmic survival probability.</summary>
	[Pure]
	public static T LogSurvivalFunction<T>(long k, long successes, long failures, long requiredSuccesses) where T : IFloatingPointIeee754<T>
	{
		var (alpha, beta) = GetShapes<T>(successes, failures, requiredSuccesses);
		return BetaBinomialFunctions.LogSurvivalFunction(failures, k, alpha, beta);
	}

	#endregion

	#region Moments

	/// <summary>Calculates the mean of the distribution.</summary>
	[Pure]
	public static T Mean<T>(long successes, long failures, long requiredSuccesses) where T : IFloatingPointIeee754<T>
	{
		var (alpha, beta) = GetShapes<T>(successes, failures, requiredSuccesses);
		return T.CreateChecked(failures) * RatioMath.FractionOfSum(alpha, beta);
	}

	/// <summary>Calculates the variance of the distribution.</summary>
	[Pure]
	public static T Variance<T>(long successes, long failures, long requiredSuccesses) where T : IFloatingPointIeee754<T>
	{
		var (alpha, beta) = GetShapes<T>(
			successes, failures, requiredSuccesses);

		if (failures == 0)
			return T.Zero;

		var n = T.CreateChecked(failures);

		var p = RatioMath.FractionOfSum(alpha, beta);
		var q = RatioMath.FractionOfSum(beta, alpha);
		var f = RatioMath.ReciprocalSum(alpha, beta, T.One);

		return n * p * q * T.FusedMultiplyAdd(n - T.One, f, T.One);
	}

	/// <summary>Calculates the univariate moment characteristics.</summary>
	[Pure]
	public static UnivariateMoments<T> CalculateMoments<T>(long successes, long failures, long requiredSuccesses) where T : IFloatingPointIeee754<T>
	{
		var (alpha, beta) = GetShapes<T>(successes, failures, requiredSuccesses);
		return BetaBinomialFunctions.CalculateMoments(failures, alpha, beta);
	}

	#endregion

	#region Factorial Moments

	/// <summary>Calculates a falling factorial moment.</summary>
	[Pure]
	public static T FactorialMoment<T>(int order, long successes, long failures, long requiredSuccesses) where T : IFloatingPointIeee754<T>
	{
		var (alpha, beta) = GetShapes<T>(successes, failures, requiredSuccesses);
		return BetaBinomialFunctions.FactorialMoment(failures, alpha, beta, order);
	}

	/// <summary>Calculates a logarithmic falling factorial moment.</summary>
	[Pure]
	public static T LogFactorialMoment<T>(int order, long successes, long failures, long requiredSuccesses) where T : IFloatingPointIeee754<T>
	{
		var (alpha, beta) = GetShapes<T>(successes, failures, requiredSuccesses);
		return BetaBinomialFunctions.LogFactorialMoment(failures, alpha, beta, order);
	}

	#endregion

	#region Generating Functions

	/// <summary>Calculates the probability generating function.</summary>
	[Pure]
	public static T ProbabilityGeneratingFunction<T>(long successes, long failures, long requiredSuccesses, T z) where T : IFloatingPointIeee754<T>
	{
		var (alpha, beta) = GetShapes<T>(successes, failures, requiredSuccesses);
		return BetaBinomialFunctions.ProbabilityGeneratingFunction(failures, alpha, beta, z);
	}

	/// <summary>Calculates the logarithmic probability generating function.</summary>
	[Pure]
	public static T LogProbabilityGeneratingFunction<T>(long successes, long failures, long requiredSuccesses, T z) where T : IFloatingPointIeee754<T>
	{
		var (alpha, beta) = GetShapes<T>(successes, failures, requiredSuccesses);
		return BetaBinomialFunctions.LogProbabilityGeneratingFunction(failures, alpha, beta, z);
	}

	#endregion

	/// <summary>Calculates the modes of the distribution.</summary>
	/// <remarks>
	/// An empty array indicates that every support point is a mode.
	/// </remarks>
	[Pure]
	public static long[] GetModes(long successes, long failures, long requiredSuccesses)
	{
		ValidateParameters(successes, failures, requiredSuccesses);

		if (failures == 0)
			return [0];

		if (successes == 1)
			return [];

		if (requiredSuccesses == 1)
			return [0];

		if (requiredSuccesses == successes)
			return [failures];

		var numerator = ((BigInteger)failures + 1) * (requiredSuccesses - 1);
		var denominator = (BigInteger)successes - 1;
		var quotient = BigInteger.DivRem(numerator, denominator, out var remainder);
		var mode = Math.Clamp((long)quotient, 0L, failures);

		if (remainder.IsZero && quotient == mode && mode > 0)
			return [mode - 1, mode];

		return [mode];
	}

	/// <summary>
	/// Converts the distribution parameters into equivalent
	/// beta-binomial shape parameters.
	/// </summary>
	[Pure]
	public static (T Alpha, T Beta) GetShapes<T>(long successes, long failures, long requiredSuccesses) where T : IFloatingPointIeee754<T>
	{
		ValidateParameters(successes, failures, requiredSuccesses);
		return (T.CreateChecked(requiredSuccesses), T.CreateChecked(successes - requiredSuccesses + 1));
	}

	private static void ValidateParameters(long successes, long failures, long requiredSuccesses)
	{
		MathArgumentException.ThrowIfNegativeOrZero(successes);
		MathArgumentException.ThrowIfNegative(failures);

		MathArgumentException.ThrowIfNegativeOrZero(requiredSuccesses);
		MathArgumentException.ThrowIfGreaterThan(requiredSuccesses, successes);
	}
}
