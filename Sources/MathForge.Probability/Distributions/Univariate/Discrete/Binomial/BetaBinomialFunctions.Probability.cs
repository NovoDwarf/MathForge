using System.Numerics;
using MathForge.Numerical.Combinatorics;
using MathForge.Numerical.SpecialFunctions.Beta;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Discrete.Binomial;

public static partial class BetaBinomialFunctions
{
	#region Probability Functions

	/// <summary>Calculates the probability mass.</summary>
	[Pure]
	public static T ProbabilityMass<T>(int n, int k, T alpha, T beta) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogProbabilityMass(n, k, alpha, beta));

	/// <summary>Calculates the logarithmic probability mass.</summary>
	[Pure]
	public static T LogProbabilityMass<T>(int n, int k, T alpha, T beta) where T : IFloatingPointIeee754<T>
		=> LogProbabilityMass((long)n, k, alpha, beta);

	/// <summary>Calculates the natural logarithm of the probability mass.</summary>
	[Pure]
	internal static T LogProbabilityMass<T>(long n, long k, T alpha, T beta) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNegative(n);

		MathGuard.ThrowIfNotFinite(alpha);
		MathGuard.ThrowIfNotFinite(beta);

		MathGuard.ThrowIfNegativeOrZero(alpha);
		MathGuard.ThrowIfNegativeOrZero(beta);
		
		return LogProbabilityMassCore(n, k, alpha, beta);
	}

	[Pure]
	private static T LogProbabilityMassCore<T>(long n, long k, T alpha, T beta) where T : IFloatingPointIeee754<T>
	{
		if (k < 0 || k > n)
			return T.NegativeInfinity;

		if (n == 0)
			return T.Zero;

		var trials = T.CreateChecked(n);

		if (NumericUtils.AreEqual(alpha, T.One) && NumericUtils.AreEqual(beta, T.One))
			return -T.LogP1(trials);

		if (k == 0)
			return T.Min(T.Zero, LogBetaRatioFunction.Calculate(beta, alpha, trials));

		if (k == n)

			return T.Min(T.Zero, LogBetaRatioFunction.Calculate(alpha, beta, trials));

		var successes = T.CreateChecked(k);
		var failures = T.CreateChecked(n - k);

		var result = LogBinomialCoefficient.Calculate<T>(n, k)
					 + LogBetaRatioFunction.Calculate(alpha, beta, successes)
					 + LogBetaRatioFunction.Calculate(beta, alpha + successes, failures);

		return T.Min(T.Zero, result);
	}

	/// <summary>Calculates the cumulative probability.</summary>
	[Pure]
	public static T CumulativeDistribution<T>(int n, int k, T alpha, T beta) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogCumulativeDistribution(n, k, alpha, beta));

	/// <summary>Calculates the logarithmic cumulative probability.</summary>
	[Pure]
	public static T LogCumulativeDistribution<T>(int n, int k, T alpha, T beta) where T : IFloatingPointIeee754<T>
		=> LogCumulativeDistribution((long)n, k, alpha, beta);

	/// <summary>Calculates the natural logarithm of the cumulative distribution.</summary>
	[Pure]
	internal static T LogCumulativeDistribution<T>(long n, long k, T alpha, T beta) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNegative(n);

		MathGuard.ThrowIfNotFinite(alpha);
		MathGuard.ThrowIfNotFinite(beta);

		MathGuard.ThrowIfNegativeOrZero(alpha);
		MathGuard.ThrowIfNegativeOrZero(beta);
		
		return LogCumulativeDistributionCore(n, k, alpha, beta);
	}

	[Pure]
	private static T LogCumulativeDistributionCore<T>(long n, long k, T alpha, T beta) where T : IFloatingPointIeee754<T>
	{
		if (k < 0)
			return T.NegativeInfinity;

		if (k >= n)
			return T.Zero;

		if (NumericUtils.AreEqual(alpha, T.One) && NumericUtils.AreEqual(beta, T.One))
			return T.LogP1(T.CreateChecked(k)) - T.LogP1(T.CreateChecked(n));

		if (k <= n / 2)
			return LogLowerTail(n, k, alpha, beta);

		var logUpper = LogLowerTail(n, n - k - 1, beta, alpha);

		if (NumericUtils.LessThanOrEqual(logUpper, Logs<T>.NegativeNaturalTwo))
			return LogMath.LogOneMinusExp(logUpper);

		return LogLowerTail(n, k, alpha, beta);
	}

	[Pure]
	private static T LogLowerTail<T>(long n, long k, T alpha, T beta) where T : IFloatingPointIeee754<T>
	{
		var logMass = LogProbabilityMassCore(n, 0, alpha, beta);
		var logSum = logMass;

		for (long i = 0; i < k; i++)
		{
			logMass += LogForwardRatio(n, i, alpha, beta);
			logSum = LogMath.LogAddExp(logSum, logMass);
		}

		return T.Min(T.Zero, logSum);
	}

	[Pure]
	private static T LogForwardRatio<T>(long n, long k, T alpha, T beta) where T : IFloatingPointIeee754<T>
	{
		var successes = T.CreateChecked(k);
		var failures = T.CreateChecked(n - k);

		return T.Log(failures)
			+ T.Log(successes + alpha)
			- T.Log(successes + T.One)
			- T.Log(failures - T.One + beta);
	}

	[Pure]
	private static T LogBackwardRatio<T>(long n, long k, T alpha, T beta) where T : IFloatingPointIeee754<T>
		=> LogForwardRatio(n, n - k, beta, alpha);

	#endregion

	#region Quantiles

	/// <summary>Calculates the quantile of the distribution.</summary>
	[Pure]
	public static int Quantile<T>(int n, T alpha, T beta, T probability) where T : IFloatingPointIeee754<T>
		=> checked((int)Quantile((long)n, alpha, beta, probability));

	/// <summary>Returns the lower quantile at the requested probability.</summary>
	[Pure]
	internal static long Quantile<T>(long n, T alpha, T beta, T probability) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNegative(n);

		MathGuard.ThrowIfNotFinite(alpha);
		MathGuard.ThrowIfNotFinite(beta);

		MathGuard.ThrowIfNegativeOrZero(alpha);
		MathGuard.ThrowIfNegativeOrZero(beta);
		MathGuard.ThrowIfNotProbability(probability);

		if (n == 0 || NumericUtils.AreEqual(probability, T.Zero))
			return 0;

		if (NumericUtils.AreEqual(probability, T.One))
			return n;

		return NumericUtils.LessThanOrEqual(probability, Fractions<T>.Half)
			? QuantileFromLowerTail(n, alpha, beta, probability)
			: QuantileFromUpperTail(n, alpha, beta, probability);
	}

	private static long QuantileFromLowerTail<T>(long n, T alpha, T beta, T probability) where T : IFloatingPointIeee754<T>
	{
		var target = T.Log(probability);

		var logMass = LogProbabilityMassCore(n, 0, alpha, beta);
		var logSum = logMass;

		for (long k = 0; k < n; k++)
		{
			if (NumericUtils.GreaterThanOrEqual(logSum, target))
				return k;

			logMass += LogForwardRatio(n, k, alpha, beta);
			logSum = LogMath.LogAddExp(logSum, logMass);
		}

		return n;
	}

	private static long QuantileFromUpperTail<T>(long n, T alpha, T beta, T probability) where T : IFloatingPointIeee754<T>
	{
		var target = T.LogP1(-probability);

		var logMass = LogProbabilityMassCore(n, n, alpha, beta);
		var logSum = logMass;

		for (var k = n; k > 0; k--)
		{
			if (NumericUtils.GreaterThan(logSum, target))
				return k;

			logMass += LogBackwardRatio(n, k, alpha, beta);
			logSum = LogMath.LogAddExp(logSum, logMass);
		}

		return 0;
	}

	#endregion

	#region Reliability

	/// <summary>Calculates the survival probability.</summary>
	[Pure]
	public static T SurvivalFunction<T>(int n, int k, T alpha, T beta) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogSurvivalFunction(n, k, alpha, beta));

	/// <summary>Calculates the logarithmic survival probability.</summary>
	[Pure]
	public static T LogSurvivalFunction<T>(int n, int k, T alpha, T beta) where T : IFloatingPointIeee754<T>
		=> LogSurvivalFunction((long)n, k, alpha, beta);

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	internal static T LogSurvivalFunction<T>(long n, long k, T alpha, T beta) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNegative(n);

		MathGuard.ThrowIfNotFinite(alpha);
		MathGuard.ThrowIfNotFinite(beta);

		MathGuard.ThrowIfNegativeOrZero(alpha);
		MathGuard.ThrowIfNegativeOrZero(beta);
		
		if (k < 0)
			return T.Zero;

		if (k >= n)
			return T.NegativeInfinity;

		return LogCumulativeDistributionCore(n, n - k - 1, beta, alpha);
	}

	#endregion
}
