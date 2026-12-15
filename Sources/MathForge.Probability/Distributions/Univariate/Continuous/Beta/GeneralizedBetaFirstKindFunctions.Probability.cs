using System.Numerics;
using MathForge.Numerical.RootFinding;
using MathForge.Numerical.SpecialFunctions.Beta;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Continuous.Beta;

public sealed partial class GeneralizedBetaFirstKindFunctions<T> where T : IFloatingPointIeee754<T>
{
	#region Probability Functions

	/// <summary>Evaluates the probability density.</summary>
	[Pure]
	public T ProbabilityDensity(T x)
		=> T.Exp(LogProbabilityDensity(x));

	/// <summary>Calculates the natural logarithm of the probability density.</summary>
	[Pure]
	public T LogProbabilityDensity(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (x < Minimum || x > Maximum)
			return T.NegativeInfinity;

		if (IsUniform)
			return -_logScale;

		if (x == Minimum)
			return LogBoundaryDensity(AlphaP);

		if (x == Maximum)
			return LogBoundaryDensity(Beta);

		var logRatio = LogMath.LogRatio(x, Scale);
		var logPower = P * logRatio;

		var result = _logNormalization;

		if (AlphaP != T.One)
			result += T.FusedMultiplyAdd(Alpha, logPower, -logRatio);

		if (Beta == T.One)
			return result;

		return T.FusedMultiplyAdd(Beta - T.One, CalculateLogPowerComplement(logRatio, logPower), result);
	}

	/// <summary>Calculates P(X ≤ x).</summary>
	[Pure]
	public T CumulativeDistribution(T x)
		=> T.Exp(LogCumulativeDistribution(x));

	/// <summary>Calculates the natural logarithm of the cumulative distribution.</summary>
	[Pure]
	public T LogCumulativeDistribution(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (x <= Minimum)
			return T.NegativeInfinity;

		if (x >= Maximum)
			return T.Zero;

		var logRatio = LogMath.LogRatio(x, Scale);

		if (IsUniform)
			return logRatio;

		return EvaluateLogBetaCumulative(logRatio, P * logRatio);
	}

	[Pure]
	private T EvaluateLogBetaCumulative(T logRatio, T logPower)
	{
		if (logPower <= Logs<T>.NegativeNaturalTwo)
			return EvaluateLogBetaLowerTail(Alpha, Beta, logPower);

		var logComplement = CalculateLogPowerComplement(logRatio, logPower);

		return LogMath.LogOneMinusExp(EvaluateLogBetaLowerTail(Beta, Alpha, logComplement));

	}

	[Pure]
	private T EvaluateLogBetaLowerTail(T shape, T oppositeShape, T logValue)
	{
		var value = T.Exp(logValue);

		if (value > T.Zero)
			return RegularizedIncompleteBetaFunction.LogCalculate(value, shape, oppositeShape);

		return T.Min(
			T.Zero,
			T.FusedMultiplyAdd(shape, logValue, -T.Log(shape) - _logBeta));
	}

	[Pure]
	private T LogBoundaryDensity(T shape)
	{
		if (shape < T.One)
			return T.PositiveInfinity;

		return shape > T.One ? T.NegativeInfinity : _logNormalization;
	}

	#endregion

	/// <summary>Returns the lower quantile at the requested probability.</summary>
	[Pure]
	public T Quantile(T p)
	{
		MathArgumentException.ThrowIfNotProbability(p);

		if (p == T.Zero)
			return Minimum;

		if (p == T.One)
			return Maximum;

		if (IsUniform)
			return Scale * p;

		if (IsSymmetric && p == Fractions<T>.Half)
			return Scale * Fractions<T>.Half;

		if (p <= Fractions<T>.Half)
		{
			var target = T.Log(p);

			return Bisection.LowerBoundRepresentable(x => LogCumulativeDistribution(x) >= target, Minimum, Maximum);
		}

		var logSurvival = T.LogP1(-p);

		return Bisection.LowerBoundRepresentable(x => LogSurvivalFunction(x) <= logSurvival, Minimum, Maximum);
	}

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public T SurvivalFunction(T x)
		=> T.Exp(LogSurvivalFunction(x));

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public T LogSurvivalFunction(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (x <= Minimum)
			return T.Zero;

		if (x >= Maximum)
			return T.NegativeInfinity;

		if (IsUniform)
			return LogMath.LogRatio(Scale - x, Scale);

		var logRatio = LogMath.LogRatio(x, Scale);

		return EvaluateLogBetaSurvival(logRatio, P * logRatio);
	}

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public T HazardFunction(T x)
		=> T.Exp(LogHazardFunction(x));

	/// <summary>Calculates the natural logarithm of the hazard function.</summary>
	[Pure]
	public T LogHazardFunction(T x)
	{
		if (T.IsNaN(x) || x > Maximum)
			return T.NaN;

		if (x < Minimum)
			return T.NegativeInfinity;

		if (x == Maximum)
			return T.PositiveInfinity;

		if (IsUniform)
			return -T.Log(Scale - x);

		if (x == Minimum)
			return LogProbabilityDensity(x);

		var logRatio = LogMath.LogRatio(x, Scale);
		var logPower = P * logRatio;
		var logComplement = CalculateLogPowerComplement(logRatio, logPower);

		var threshold = Constants.LogAsymptoticTolerance;

		if (logComplement >= threshold || T.Log(Alpha) + logComplement >= threshold || T.Log(Beta) + logComplement >= threshold)
			return LogProbabilityDensity(x) - EvaluateLogBetaSurvival(logRatio, logPower);

		var logJacobian = _logP - _logScale + logPower - logRatio;

		return T.Log(Beta) + logJacobian - logComplement;

	}

	/// <summary>Calculates the negative logarithm of the survival probability.</summary>
	[Pure]
	public T CumulativeHazardFunction(T x)
		=> -LogSurvivalFunction(x);

	#endregion
}
