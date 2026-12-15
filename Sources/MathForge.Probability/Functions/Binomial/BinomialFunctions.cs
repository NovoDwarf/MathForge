using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerical.Functions.Special.Beta;
using MathForge.Numerical.Functions.Special.Gamma;
using MathForge.Numerical.RootFinding;
using MathForge.Numerical.Stability;
using MathForge.Numerical.Summation;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Integers;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Functions.Binomial;

/// <summary>
/// Provides probability and moment functions for the binomial distribution.
/// </summary>
public static class BinomialFunctions
{
	/// <summary>Calculates the cumulant of the specified order.</summary>
	[Pure]
	public static T Cumulant<T>(int n, T p, int order) where T : IFloatingPointIeee754<T>
	{
		ValidateParameters(n, p);
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(order);

		if (n == 0)
			return T.Zero;

		return T.CreateChecked(n)
		       * BernoulliCumulants.Calculate(p, order);
	}
	
	#region Probability Mass

	/// <summary>
	/// Calculates the probability mass at the specified number of successes.
	/// </summary>
	[Pure]
	public static T ProbabilityMass<T>(int n, int k, T p) where T : IFloatingPointIeee754<T> 
		=> T.Exp(LogProbabilityMass(n, k, p));

	/// <summary>
	/// Calculates the natural logarithm of the probability mass.
	/// </summary>
	[Pure]
	public static T LogProbabilityMass<T>(int n, int k, T p) where T : IFloatingPointIeee754<T>
	{
		ValidateParameters(n, p);

		if (k < 0 || k > n)
			return T.NegativeInfinity;

		if (n == 0)
			return T.Zero;

		if (T.IsZero(p))
			return k == 0 ? T.Zero : T.NegativeInfinity;

		if (p == T.One)
			return k == n ? T.Zero : T.NegativeInfinity;

		var trials = T.CreateChecked(n);

		if (k == 0)
			return trials * T.LogP1(-p);

		if (k == n)
			return trials * T.Log(p);

		var successes = T.CreateChecked(k);
		var failures = T.CreateChecked(n - k);
		var q = T.One - p;

		var correction = StirlingFunctions.Error(trials)
		                 - StirlingFunctions.Error(successes)
		                 - StirlingFunctions.Error(failures);

		var deviance = DevianceFunctions.Calculate(successes, trials * p)
		               + DevianceFunctions.Calculate(failures, trials * q);

		var logNormalization = Maths<T>.LnTau
		                       + T.Log(successes)
		                       + T.Log(failures)
		                       - T.Log(trials);

		return T.Min(T.Zero, correction - deviance - Fractions<T>.Half * logNormalization);
	}

	#endregion

	#region Cumulative Distribution

	/// <summary>
	/// Calculates the probability of at most k successes.
	/// </summary>
	[Pure]
	public static T CumulativeDistribution<T>(int n, int k, T p) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogCumulativeDistribution(n, k, p));

	/// <summary>
	/// Calculates the natural logarithm of the cumulative probability.
	/// </summary>
	[Pure]
	public static T LogCumulativeDistribution<T>(int n, int k, T p) where T : IFloatingPointIeee754<T>
	{
		ValidateParameters(n, p);

		if (k < 0)
			return T.NegativeInfinity;

		if (k >= n || T.IsZero(p))
			return T.Zero;

		if (p == T.One)
			return T.NegativeInfinity;

		if (k == 0)
			return T.CreateChecked(n) * T.LogP1(-p);

		return RegularizedIncompleteBetaFunction.LogComplement(p, T.CreateChecked(k + 1), T.CreateChecked(n - k));
	}

	#endregion

	#region Survival Function

	/// <summary>
	/// Calculates the probability of more than k successes.
	/// </summary>
	[Pure]
	public static T SurvivalFunction<T>(int n, int k, T p) where T : IFloatingPointIeee754<T> 
		=> T.Exp(LogSurvivalFunction(n, k, p));

	/// <summary>
	/// Calculates the natural logarithm of the survival probability.
	/// </summary>
	[Pure]
	public static T LogSurvivalFunction<T>(int n, int k, T p) where T : IFloatingPointIeee754<T>
	{
		ValidateParameters(n, p);

		if (k < 0)
			return T.Zero;

		if (k >= n || T.IsZero(p))
			return T.NegativeInfinity;

		if (p == T.One)
			return T.Zero;

		if (k == 0)
			return LogMath.LogOneMinusExp(T.CreateChecked(n) * T.LogP1(-p));

		return RegularizedIncompleteBetaFunction.LogCalculate(p, T.CreateChecked(k + 1), T.CreateChecked(n - k));
	}

	#endregion

	#region Quantiles

	/// <summary>
	/// Calculates the smallest number of successes whose cumulative
	/// probability is greater than or equal to the specified probability.
	/// </summary>
	[Pure]
	public static int Quantile<T>(int n, T p, T probability) where T : IFloatingPointIeee754<T>
	{
		ValidateParameters(n, p);
		ValidateProbability(probability, nameof(probability));

		if (n == 0 || T.IsZero(p))
			return 0;

		if (p == T.One)
			return n;

		if (T.IsZero(probability))
			return 0;

		if (probability == T.One)
			return n;

		if (probability <= Fractions<T>.Half)
		{
			var target = T.Log(probability);

			return Bisection.LowerBound(k => LogCumulativeDistribution(n, k, p) >= target, 0, n);
		}

		var tail = T.LogP1(-probability);

		return Bisection.LowerBound(k => LogSurvivalFunction(n, k, p) <= tail, 0, n);
	}

	#endregion

	#region Moments

	/// <summary>Calculates a raw moment.</summary>
	[Pure]
	public static T RawMoment<T>(int n, T p, int order) where T : IFloatingPointIeee754<T>
	{
		ValidateParameters(n, p);
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		if (order == 0)
			return T.One;

		if (n == 0 || p == T.Zero)
			return T.Zero;

		if (p == T.One)
			return IntegerPower.Calculate(T.CreateChecked(n), order);

		var mean = T.CreateChecked(n) * p;
		var variance = mean * (T.One - p);

		return order switch
		{
			1 => mean,
			2 => T.FusedMultiplyAdd(mean, mean, variance),
			_ => MomentMath.RawMomentFromCumulants(r => Cumulant(n, p, r), order)
		};
	}
	
	/// <summary>Calculates a central moment.</summary>
	[Pure]
	public static T CentralMoment<T>(int n, T p, int order) where T : IFloatingPointIeee754<T>
	{
		ValidateParameters(n, p);
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		if (order == 0)
			return T.One;

		if (order == 1 || n == 0 || p == T.Zero || p == T.One)
			return T.Zero;

		if (p == Fractions<T>.Half && (order & 1) != 0)
			return T.Zero;

		var variance = T.CreateChecked(n) * p * (T.One - p);

		return order switch
		{
			2 => variance,
			3 => Cumulant(n, p, 3),
			4 => T.FusedMultiplyAdd(Numbers<T>.Three * variance, variance, Cumulant(n, p, 4)),
			_ => MomentMath.CentralMomentFromCumulants(r => Cumulant(n, p, r), order)
		};
	}
	
	/// <summary>Calculates a standardized moment.</summary>
	[Pure]
	public static T StandardizedMoment<T>(int n, T p, int order) where T : IFloatingPointIeee754<T>
	{
		ValidateParameters(n, p);
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		if (order == 0)
			return T.One;

		if (n == 0 || p == T.Zero || p == T.One)
			return T.NaN;

		switch (order)
		{
			case 1: return T.Zero;
			case 2: return T.One;
		}

		if (p == Fractions<T>.Half && (order & 1) != 0)
			return T.Zero;

		var moments = CalculateMoments(n, p);

		return order switch
		{
			3 => moments.Skewness,
			4 => moments.Kurtosis,
			_ => MomentMath.StandardizedMomentFromCumulants(r => Cumulant(n, p, r), order)
		};
	}
	
	/// <summary>
	/// Calculates the univariate moment characteristics.
	/// </summary>
	[Pure]
	public static UnivariateMoments<T> CalculateMoments<T>(int n, T p) where T : IFloatingPointIeee754<T>
	{
		ValidateParameters(n, p);

		var trials = T.CreateChecked(n);
		var q = T.One - p;

		var mean = trials * p;

		if (n == 0 || T.IsZero(p) || p == T.One)
			return UnivariateMoments<T>.Degenerate(mean);

		var variance = mean * q;
		var deviation = T.Sqrt(variance);
		var skewness = (q - p) / deviation;
		var excessKurtosis = T.FusedMultiplyAdd(-Numbers<T>.Six, p * q, T.One) / variance;

		return new UnivariateMoments<T>(mean, variance, skewness, excessKurtosis);
	}

	/// <summary>
	/// Calculates the falling factorial moment of the specified order.
	/// </summary>
	[Pure]
	public static T FactorialMoment<T>(int n, T p, int order) where T : IFloatingPointIeee754<T>
	{
		ValidateParameters(n, p);
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		if (order == 0)
			return T.One;

		if (order > n || T.IsZero(p))
			return T.Zero;

		var result = T.One;

		for (var i = 0; i < order; i++)
			result *= T.CreateChecked(n - i) * p;

		return result;
	}
	
	/// <summary>
	/// Calculates the logarithm of a falling factorial moment.
	/// </summary>
	[Pure]
	public static T LogFactorialMoment<T>(int n, T p, int order) where T : IFloatingPointIeee754<T>
	{
		ValidateParameters(n, p);
		ArgumentOutOfRangeException.ThrowIfNegative(order);

		if (order == 0)
			return T.Zero;

		if (order > n || p == T.Zero)
			return T.NegativeInfinity;

		var sum = new CompensatedSum<T>();
		var logP = T.Log(p);

		for (var i = 0; i < order; i++)
			sum.Add(T.Log(T.CreateChecked(n - i)) + logP);

		return sum.Value;
	}

	#endregion

	#region Modes

	/// <summary>
	/// Calculates all modes of the distribution.
	/// </summary>
	[Pure]
	public static int[] GetModes<T>(int n, T p) where T : IFloatingPointIeee754<T>
	{
		ValidateParameters(n, p);

		if (n == 0 || T.IsZero(p))
			return [0];

		if (p == T.One)
			return [n];

		var location = (T.CreateChecked(n) + T.One) * p;
		var mode = int.CreateSaturating(T.Floor(location));

		if (T.IsInteger(location) && mode > 0 && mode <= n)
			return [mode - 1, mode];

		return [Math.Clamp(mode, 0, n)];
	}

	#endregion

	#region Generating Functions

	/// <summary>Calculates the probability generating function.</summary>
	[Pure]
	public static T ProbabilityGeneratingFunction<T>(int n, T p, T z) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogProbabilityGeneratingFunction(n, p, z));

	/// <summary>Calculates the logarithmic probability generating function.</summary>
	[Pure]
	public static T LogProbabilityGeneratingFunction<T>(int n, T p, T z) where T : IFloatingPointIeee754<T>
	{
		ValidateParameters(n, p);
		MathArgumentException.ThrowIfNotProbability(z);

		if (n == 0 || p == T.Zero || z == T.One)
			return T.Zero;

		var trials = T.CreateChecked(n);

		if (p == T.One)
			return trials * T.Log(z);

		if (z == T.Zero)
			return trials * T.LogP1(-p);

		var logValue = LogMath.LogAddExp(T.LogP1(-p), T.Log(p) + T.Log(z));

		return trials * logValue;
	}

	/// <summary>Calculates the moment generating function.</summary>
	[Pure]
	public static T MomentGeneratingFunction<T>(int n, T p, T t) where T : IFloatingPointIeee754<T>
		=> T.Exp(LogMomentGeneratingFunction(n, p, t));

	/// <summary>Calculates the logarithmic moment generating function.</summary>
	[Pure]
	public static T LogMomentGeneratingFunction<T>(int n, T p, T t) where T : IFloatingPointIeee754<T>
	{
		ValidateParameters(n, p);

		if (T.IsNaN(t))
			return T.NaN;

		if (n == 0 || p == T.Zero || t == T.Zero)
			return T.Zero;

		var trials = T.CreateChecked(n);

		if (p == T.One)
			return trials * t;

		if (T.Abs(t) <= Fractions<T>.Half)
			return trials * T.LogP1(p * T.ExpM1(t));

		return trials * LogMath.LogAddExp(T.LogP1(-p), T.Log(p) + t);
	}

	/// <summary>Calculates the cumulant generating function.</summary>
	[Pure]
	public static T CumulantGeneratingFunction<T>(int n, T p, T t) where T : IFloatingPointIeee754<T>
		=> LogMomentGeneratingFunction(n, p, t);

	#endregion
	
	#region Validation

	private static void ValidateParameters<T>(int n, T p) where T : IFloatingPointIeee754<T>
	{
		ArgumentOutOfRangeException.ThrowIfNegative(n);

		ValidateProbability(p, nameof(p));
	}

	private static void ValidateProbability<T>(T value, string parameterName) where T : IFloatingPointIeee754<T>
	{
		if (!T.IsFinite(value) || value < T.Zero || value > T.One)
			throw new ArgumentOutOfRangeException(parameterName);
	}

	#endregion
}