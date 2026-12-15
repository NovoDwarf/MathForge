using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerical.Functions.Combinatorics;
using MathForge.Numerical.Functions.Special.Beta;
using MathForge.Numerical.Stability;
using MathForge.Numerical.Summation;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Functions.Binomial;

/// <summary>
/// Provides probability and moment functions for the
/// beta-binomial distribution.
/// </summary>
public static class BetaBinomialFunctions
{
	#region Probability Mass

	/// <summary>Calculates the probability mass.</summary>
	[Pure]
	public static T ProbabilityMass<T>(int n, int k, T alpha, T beta) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogProbabilityMass(n, k, alpha, beta));

	/// <summary>Calculates the logarithmic probability mass.</summary>
	[Pure]
	public static T LogProbabilityMass<T>(int n, int k, T alpha, T beta) where T : IFloatingPointIeee754<T>
	{
		ValidateParameters(n, alpha, beta);

		return LogProbabilityMassCore(n, k, alpha, beta);
	}

	[Pure]
	private static T LogProbabilityMassCore<T>(int n, int k, T alpha, T beta) where T : IFloatingPointIeee754<T>
	{
		if (k < 0 || k > n)
			return T.NegativeInfinity;

		if (n == 0)
			return T.Zero;

		var trials = T.CreateChecked(n);

		if (alpha == T.One && beta == T.One)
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

	#endregion

	#region Cumulative Distribution

	/// <summary>Calculates the cumulative probability.</summary>
	[Pure]
	public static T CumulativeDistribution<T>(int n, int k, T alpha, T beta) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogCumulativeDistribution(n, k, alpha, beta));

	/// <summary>Calculates the logarithmic cumulative probability.</summary>
	[Pure]
	public static T LogCumulativeDistribution<T>(int n, int k, T alpha, T beta) where T : IFloatingPointIeee754<T>
	{
		ValidateParameters(n, alpha, beta);

		return LogCumulativeDistributionCore(n, k, alpha, beta);
	}

	[Pure]
	private static T LogCumulativeDistributionCore<T>(int n, int k, T alpha, T beta) where T : IFloatingPointIeee754<T>
	{
		if (k < 0)
			return T.NegativeInfinity;

		if (k >= n)
			return T.Zero;

		if (alpha == T.One && beta == T.One)
			return T.LogP1(T.CreateChecked(k)) - T.LogP1(T.CreateChecked(n));
		
		if (k <= n / 2)
			return LogLowerTail(n, k, alpha, beta);

		var logUpper = LogLowerTail(n, n - k - 1, beta, alpha);

		if (logUpper <= Logs<T>.NegativeNaturalTwo)
			return LogMath.LogOneMinusExp(logUpper);

		return LogLowerTail(n, k, alpha, beta);
	}

	#endregion

	#region Survival Function

	/// <summary>Calculates the survival probability.</summary>
	[Pure]
	public static T SurvivalFunction<T>(int n, int k, T alpha, T beta) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogSurvivalFunction(n, k, alpha, beta));

	/// <summary>Calculates the logarithmic survival probability.</summary>
	[Pure]
	public static T LogSurvivalFunction<T>(int n, int k, T alpha, T beta) where T : IFloatingPointIeee754<T>
	{
		ValidateParameters(n, alpha, beta);

		if (k < 0)
			return T.Zero;

		if (k >= n)
			return T.NegativeInfinity;

		return LogCumulativeDistributionCore(n, n - k - 1, beta, alpha);
	}

	#endregion

	#region Quantiles

	/// <summary>Calculates the quantile of the distribution.</summary>
	[Pure]
	public static int Quantile<T>(int n, T alpha, T beta, T probability) where T : IFloatingPointIeee754<T>
	{
		ValidateParameters(n, alpha, beta);
		MathArgumentException.ThrowIfNotProbability(probability);

		if (n == 0 || probability == T.Zero)
			return 0;

		if (probability == T.One)
			return n;

		return probability <= Fractions<T>.Half
			? QuantileFromLowerTail(n, alpha, beta, probability)
			: QuantileFromUpperTail(n, alpha, beta, probability);
	}

	private static int QuantileFromLowerTail<T>(int n, T alpha, T beta, T probability) where T : IFloatingPointIeee754<T>
	{
		var target = T.Log(probability);

		var logMass = LogProbabilityMassCore(n, 0, alpha, beta);
		var logSum = logMass;

		for (var k = 0; k < n; k++)
		{
			if (logSum >= target)
				return k;

			logMass += LogForwardRatio(n, k, alpha, beta);
			logSum = LogMath.LogAddExp(logSum, logMass);
		}

		return n;
	}

	private static int QuantileFromUpperTail<T>(int n, T alpha, T beta, T probability) where T : IFloatingPointIeee754<T>
	{
		var target = T.LogP1(-probability);

		var logMass = LogProbabilityMassCore(n, n, alpha, beta);
		var logSum = logMass;

		for (var k = n; k > 0; k--)
		{
			if (logSum > target)
				return k;

			logMass += LogBackwardRatio(n, k, alpha, beta);
			logSum = LogMath.LogAddExp(logSum, logMass);
		}

		return 0;
	}

	#endregion

	#region Moments

	/// <summary>Calculates the univariate moment characteristics.</summary>
	[Pure]
	public static UnivariateMoments<T> CalculateMoments<T>(int n, T alpha, T beta) where T : IFloatingPointIeee754<T>
	{
		ValidateParameters(n, alpha, beta);

		if (n == 0)
			return UnivariateMoments<T>.Degenerate(T.Zero);

		var trials = T.CreateChecked(n);

		var p = RatioMath.FractionOfSum(alpha, beta);
		var q = RatioMath.FractionOfSum(beta, alpha);

		var f = RatioMath.ReciprocalSum(alpha, beta, T.One);

		var mean = trials * p;

		var correction = T.FusedMultiplyAdd(
			trials - T.One, f, T.One);

		var variance = mean * q * correction;

		if (variance == T.Zero)
			return new UnivariateMoments<T>(mean, variance, T.NaN, T.NaN);

		var deviation = T.Sqrt(variance);

		var skewness = (q - p)
		               * T.FusedMultiplyAdd(Numbers<T>.Two * trials - T.One, f, T.One)
		               / ((T.One + f) * deviation);

		var excessKurtosis = CalculateExcessKurtosis(trials, p, q, f);

		return new UnivariateMoments<T>(mean, variance, skewness, excessKurtosis);
	}

	private static T CalculateExcessKurtosis<T>(T n, T p, T q, T f) where T : IFloatingPointIeee754<T>
	{
		var two = Numbers<T>.Two;
		var three = Numbers<T>.Three;
		var six = Numbers<T>.Six;

		var pq = p * q;
		var difference = q - p;

		var nf = n * f;

		var a = T.One + nf - f;
		var b = T.One + f;
		var c = T.One + two * f;

		var polynomial =
			T.One
			+ six * nf
			- three * f
			+ six * nf * (nf - f)
			+ two * f * f;

		var numerator =
			difference * difference * polynomial
			- two * pq * a
			* (T.One + three * nf - f);

		return numerator / (n * pq * a * b * c);
	}

	/// <summary>Calculates a falling factorial moment.</summary>
	[Pure]
	public static T FactorialMoment<T>(int n, T alpha, T beta, int order) where T : IFloatingPointIeee754<T>
	{
		ValidateParameters(n, alpha, beta);
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		if (order == 0)
			return T.One;

		if (order > n)
			return T.Zero;

		var result = T.One;

		for (var i = 0; i < order; i++)
		{
			var ratio = RatioMath.FractionOfSum(alpha + T.CreateChecked(i), beta);

			result *= T.CreateChecked(n - i) * ratio;

			if (!T.IsFinite(result) || T.IsZero(result))
				return T.Exp(LogFactorialMoment(n, alpha, beta, order));
		}

		return result;
	}

	/// <summary>Calculates a logarithmic falling factorial moment.</summary>
	[Pure]
	public static T LogFactorialMoment<T>(int n, T alpha, T beta, int order) where T : IFloatingPointIeee754<T>
	{
		ValidateParameters(n, alpha, beta);
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		if (order == 0)
			return T.Zero;

		if (order > n)
			return T.NegativeInfinity;

		var sum = new CompensatedSum<T>();

		for (var i = 0; i < order; i++)
		{
			var a = alpha + T.CreateChecked(i);

			sum.Add(T.Log(T.CreateChecked(n - i)) + RatioMath.LogFractionOfSum(a, beta));
		}

		return sum.Value;
	}

	#endregion

	#region Generating Functions

	/// <summary>Calculates the probability generating function.</summary>
	[Pure]
	public static T ProbabilityGeneratingFunction<T>(int n, T alpha, T beta, T z) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogProbabilityGeneratingFunction(n, alpha, beta, z));

	/// <summary>Calculates the logarithmic probability generating function.</summary>
	[Pure]
	public static T LogProbabilityGeneratingFunction<T>(int n, T alpha, T beta, T z) where T : IFloatingPointIeee754<T>
	{
		ValidateParameters(n, alpha, beta);
		MathArgumentException.ThrowIfNotProbability(z);

		if (n == 0 || z == T.One)
			return T.Zero;

		var logMass = LogProbabilityMassCore(n, 0, alpha, beta);

		if (z == T.Zero)
			return logMass;

		var logZ = T.Log(z);
		var logSum = logMass;

		for (var k = 0; k < n; k++)
		{
			logMass += LogForwardRatio(n, k, alpha, beta);

			var logTerm = T.FusedMultiplyAdd(T.CreateChecked(k + 1), logZ, logMass);

			logSum = LogMath.LogAddExp(logSum, logTerm);
		}

		return T.Min(T.Zero, logSum);
	}

	#endregion

	#region Modes

	/// <summary>Calculates the modes of the distribution.</summary>
	/// <remarks>
	/// An empty array indicates that every support point is a mode.
	/// </remarks>
	[Pure]
	public static int[] GetModes<T>(int n, T alpha, T beta) where T : IFloatingPointIeee754<T>
	{
		ValidateParameters(n, alpha, beta);

		if (n == 0)
			return [0];

		if (n == 1)
		{
			if (alpha == beta)
				return [0, 1];

			return alpha > beta ? [1] : [0];
		}

		if (alpha == T.One && beta == T.One)
			return [];

		if (alpha <= T.One && beta >= T.One)
			return [0];

		if (alpha >= T.One && beta <= T.One)
			return [n];

		if (alpha < T.One && beta < T.One)
		{
			if (alpha == beta)
				return [0, n];

			return alpha < beta ? [0] : [n];
		}

		var ratio = RatioMath.FractionOfSum(alpha - T.One, beta - T.One);
		var location = (T.CreateChecked(n) + T.One) * ratio;
		var mode = Math.Clamp(int.CreateSaturating(T.Floor(location)), 0, n);

		if (mode > 0)
		{
			var comparisonP = CompareAdjacentMasses(n, mode - 1, alpha, beta);

			switch (comparisonP)
			{
				case 0: return [mode - 1, mode];
				case < 0: return [mode - 1];
			}
		}

		if (mode >= n) 
			return [mode];
		
		var comparisonN = CompareAdjacentMasses(n, mode, alpha, beta);

		return comparisonN switch
		{
			0 => [mode, mode + 1],
			> 0 => [mode + 1],
			_ => [mode]
		};
	}

	private static int CompareAdjacentMasses<T>(int n, int k, T alpha, T beta) where T : IFloatingPointIeee754<T>
	{
		var a = alpha - T.One;
		var b = beta - T.One;

		var scale = T.Max(a, b);

		var left = T.CreateChecked(n - k) * (a / scale);
		var right = T.CreateChecked(k + 1) * (b / scale);

		return left.CompareTo(right);
	}

	#endregion

	#region Numerical Functions

	[Pure]
	private static T LogLowerTail<T>(int n, int k, T alpha, T beta) where T : IFloatingPointIeee754<T>
	{
		var logMass = LogProbabilityMassCore(n, 0, alpha, beta);
		var logSum = logMass;

		for (var i = 0; i < k; i++)
		{
			logMass += LogForwardRatio(n, i, alpha, beta);
			logSum = LogMath.LogAddExp(logSum, logMass);
		}

		return T.Min(T.Zero, logSum);
	}

	[Pure]
	private static T LogForwardRatio<T>(int n, int k, T alpha, T beta) where T : IFloatingPointIeee754<T>
	{
		var successes = T.CreateChecked(k);
		var failures = T.CreateChecked(n - k);

		return T.Log(failures)
			+ T.Log(successes + alpha)
			- T.Log(successes + T.One)
			- T.Log(failures - T.One + beta);
	}

	[Pure]
	private static T LogBackwardRatio<T>(int n, int k, T alpha, T beta) where T : IFloatingPointIeee754<T>
		=> LogForwardRatio(n, n - k, beta, alpha);

	#endregion

	#region Validation

	private static void ValidateParameters<T>(int n, T alpha, T beta) where T : IFloatingPointIeee754<T>
	{
		ArgumentOutOfRangeException.ThrowIfNegative(n);

		MathArgumentException.ThrowIfNotFinite(alpha);
		MathArgumentException.ThrowIfNotFinite(beta);

		MathArgumentException.ThrowIfNegativeOrZero(alpha);
		MathArgumentException.ThrowIfNegativeOrZero(beta);
	}

	#endregion
}