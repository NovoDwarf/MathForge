using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Numerical.SpecialFunctions.Gamma;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Discrete.Geometric;

/// <summary>
/// Provides probability and characteristic functions for the
/// geometric distribution counting trials until the first success.
/// </summary>
internal sealed class GeometricFunctions<TInteger, TReal>
	where TInteger : IBinaryInteger<TInteger>
	where TReal : IFloatingPointIeee754<TReal>
{
	private readonly TReal _logP;
	private readonly TReal _logQ;
	
	/// <summary>Initializes the geometric functions.</summary>
	public GeometricFunctions(TReal probability)
	{
		MathGuard.ThrowIfNotProbability(probability);
		MathGuard.ThrowIfNegativeOrZero(probability);

		P = probability;
		Q = TReal.One - probability;

		_logP = TReal.Log(probability);
		_logQ = TReal.LogP1(-probability);
	}
	
	/// <summary>The probability of success.</summary>
	public TReal P { get; }

	/// <summary>The probability of failure.</summary>
	public TReal Q { get; }
	
	/// <summary>
	/// Indicates whether the distribution is concentrated at one.
	/// </summary>
	public bool IsDegenerate => NumericUtils.AreEqual(P, TReal.One);

	#region Characteristics

	/// <summary>The expected number of trials.</summary>
	public TReal Mean => TReal.One / P;

	/// <summary>The variance of the distribution.</summary>
	public TReal Variance => (Q / P) / P;

	/// <summary>The standard deviation of the distribution.</summary>
	public TReal StandardDeviation => TReal.Sqrt(Q) / P;

	/// <summary>The skewness of the distribution.</summary>
	public TReal Skewness => IsDegenerate
		? TReal.NaN
		: (TReal.One + Q) / TReal.Sqrt(Q);

	/// <summary>The excess kurtosis of the distribution.</summary>
	public TReal ExcessKurtosis => IsDegenerate
		? TReal.NaN
		: Numbers<TReal>.Six + P * (P / Q);

	/// <summary>The univariate moment characteristics.</summary>
	public UnivariateMoments<TReal> Moments => IsDegenerate
		? UnivariateMoments<TReal>.MeanOne
		: new UnivariateMoments<TReal>(Mean, Variance, Skewness, ExcessKurtosis);

	#endregion

	#region Probability Functions

	/// <summary>
	/// Calculates the probability mass at the specified number of trials.
	/// </summary>
	[Pure]
	public TReal ProbabilityMass(TInteger x)
		=> TReal.Exp(LogProbabilityMass(x));

	/// <summary>
	/// Calculates the natural logarithm of the probability mass.
	/// </summary>
	[Pure]
	public TReal LogProbabilityMass(TInteger x)
	{
		if (x < TInteger.One)
			return TReal.NegativeInfinity;

		if (x == TInteger.One)
			return _logP;

		if (IsDegenerate)
			return TReal.NegativeInfinity;

		var failures = TReal.CreateSaturating(x - TInteger.One);

		return TReal.FusedMultiplyAdd(failures, _logQ, _logP);
	}

	/// <summary>
	/// Calculates the cumulative distribution function.
	/// </summary>
	[Pure]
	public TReal CumulativeDistribution(TInteger x)
		=> -TReal.ExpM1(LogSurvivalFunction(x));

	/// <summary>
	/// Calculates the natural logarithm of the cumulative probability.
	/// </summary>
	[Pure]
	public TReal LogCumulativeDistribution(TInteger x)
		=> LogMath.LogOneMinusExp(LogSurvivalFunction(x));

	#endregion

	#region Quantiles

	/// <summary>
	/// Calculates the smallest number of trials whose cumulative
	/// probability is greater than or equal to the specified probability.
	/// </summary>
	[Pure]
	public TInteger Quantile(TReal p)
	{
		MathGuard.ThrowIfNotProbability(p);

		if (IsDegenerate || TReal.IsZero(p))
			return TInteger.One;

		MathGuard.ThrowIfEquals(p, TReal.One, MathGuardExceptionKind.Overflow, null, "The quantile at probability one is infinite.");

		var target = TReal.LogP1(-p);
		var result = TReal.Max(TReal.One, TReal.Ceiling(target / _logQ));

		EnsureQuantileRepresentable(result);

		// Correct rounding near integer boundaries.
		if (NumericUtils.GreaterThan(result, TReal.One) && NumericUtils.LessThanOrEqual((result - TReal.One) * _logQ, target))
			result -= TReal.One;
		else if (NumericUtils.GreaterThan(result * _logQ, target)) result += TReal.One;

		EnsureQuantileRepresentable(result);

		return TInteger.CreateChecked(result);
	}

	private static void EnsureQuantileRepresentable(TReal value)
	{
		MathGuard.ThrowIfNotFinite(value, MathGuardExceptionKind.Overflow, null, "Quantile exceeds the numerical range.");
		MathGuard.ThrowIfGreaterThan(value, Floats<TReal>.MaxSafeInteger, MathGuardExceptionKind.Overflow, null, "Quantile exceeds the numerical range.");
	}

	#endregion

	#region Reliability

	/// <summary>
	/// Calculates the survival probability.
	/// </summary>
	[Pure]
	public TReal SurvivalFunction(TInteger x)
		=> TReal.Exp(LogSurvivalFunction(x));

	/// <summary>
	/// Calculates the natural logarithm of the survival probability.
	/// </summary>
	[Pure]
	public TReal LogSurvivalFunction(TInteger x)
	{
		if (x < TInteger.One)
			return TReal.Zero;

		if (IsDegenerate)
			return TReal.NegativeInfinity;

		return TReal.CreateSaturating(x) * _logQ;
	}

	#endregion

	#region Factorial Moments

	/// <summary>
	/// Calculates the falling factorial moment.
	/// </summary>
	[Pure]
	public TReal FactorialMoment(int order)
		=> TReal.Exp(LogFactorialMoment(order));

	/// <summary>
	/// Calculates the natural logarithm of a falling factorial moment.
	/// </summary>
	[Pure]
	public TReal LogFactorialMoment(int order)
	{
		MathGuard.ThrowIfNegative(order);

		switch (order)
		{
			case 0: return TReal.Zero;
			case 1: return -_logP;
		}

		if (IsDegenerate)
			return TReal.NegativeInfinity;

		var r = TReal.CreateChecked(order);

		return LogGammaFunction.Calculate(r + TReal.One) + (r - TReal.One) * _logQ - r * _logP;
	}

	#endregion

	/// <summary>
	/// Calculates the cumulant of the specified order.
	/// </summary>
	[Pure]
	public TReal Cumulant(int order)
	{
		MathGuard.ThrowIfNegativeOrZero(order);

		if (order == 1)
			return Mean;

		if (IsDegenerate)
			return TReal.Zero;

		return GeometricCumulants.Calculate(P, order);
	}

	/// <summary>
	/// Calculates the probability generating function.
	/// </summary>
	[Pure]
	public TReal ProbabilityGeneratingFunction(TReal z)
	{
		MathGuard.ThrowIfNotProbability(z);

		if (TReal.IsZero(z))
			return TReal.Zero;

		if (NumericUtils.AreEqual(z, TReal.One))
			return TReal.One;

		if (IsDegenerate)
			return z;

		var numerator = P * z;
		var denominator = (TReal.One - z) + numerator;

		return numerator / denominator;
	}
}
