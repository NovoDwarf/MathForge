using System.Numerics;
using MathForge.Numerical.RootFinding;
using MathForge.Numerical.SpecialFunctions.Beta;
using MathForge.Numerics;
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

		if (NumericUtils.LessThan(x, Minimum) || NumericUtils.GreaterThan(x, Maximum))
			return T.NegativeInfinity;

		if (IsUniform)
			return -_logScale;

		if (NumericUtils.AreEqual(x, Minimum))
			return LogBoundaryDensity(AlphaP);

		if (NumericUtils.AreEqual(x, Maximum))
			return LogBoundaryDensity(Beta);

		var logRatio = LogMath.LogRatio(x, Scale);
		var logPower = P * logRatio;

		var result = _logNormalization;

		if (!NumericUtils.AreEqual(AlphaP, T.One))
			result += T.FusedMultiplyAdd(Alpha, logPower, -logRatio);

		if (NumericUtils.AreEqual(Beta, T.One))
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

		if (NumericUtils.LessThanOrEqual(x, Minimum))
			return T.NegativeInfinity;

		if (NumericUtils.GreaterThanOrEqual(x, Maximum))
			return T.Zero;

		var logRatio = LogMath.LogRatio(x, Scale);

		if (IsUniform)
			return logRatio;

		return EvaluateLogBetaCumulative(logRatio, P * logRatio);
	}

	[Pure]
	private T EvaluateLogBetaCumulative(T logRatio, T logPower)
	{
		if (NumericUtils.LessThanOrEqual(logPower, Logs<T>.NegativeNaturalTwo))
			return EvaluateLogBetaLowerTail(Alpha, Beta, logPower);

		var logComplement = CalculateLogPowerComplement(logRatio, logPower);

		return LogMath.LogOneMinusExp(EvaluateLogBetaLowerTail(Beta, Alpha, logComplement));

	}

	[Pure]
	private T EvaluateLogBetaLowerTail(T shape, T oppositeShape, T logValue)
	{
		var value = T.Exp(logValue);

		if (NumericUtils.GreaterThan(value, T.Zero))
			return RegularizedIncompleteBetaFunction.LogCalculate(value, shape, oppositeShape);

		return T.Min(
			T.Zero,
			T.FusedMultiplyAdd(shape, logValue, -T.Log(shape) - _logBeta));
	}

	[Pure]
	private T LogBoundaryDensity(T shape)
	{
		if (NumericUtils.LessThan(shape, T.One))
			return T.PositiveInfinity;

		return NumericUtils.GreaterThan(shape, T.One) ? T.NegativeInfinity : _logNormalization;
	}

	#endregion

	/// <summary>Returns the lower quantile at the requested probability.</summary>
	[Pure]
	public T Quantile(T p)
	{
		MathGuard.ThrowIfNotProbability(p);

		if (NumericUtils.AreEqual(p, T.Zero))
			return Minimum;

		if (NumericUtils.AreEqual(p, T.One))
			return Maximum;

		if (IsUniform)
			return Scale * p;

		if (IsSymmetric && NumericUtils.AreEqual(p, Fractions<T>.Half))
			return Scale * Fractions<T>.Half;

		if (NumericUtils.LessThanOrEqual(p, Fractions<T>.Half))
		{
			var target = T.Log(p);

			return Bisection.LowerBoundRepresentable(x => NumericUtils.GreaterThanOrEqual(LogCumulativeDistribution(x), target), Minimum, Maximum);
		}

		var logSurvival = T.LogP1(-p);

		return Bisection.LowerBoundRepresentable(x => NumericUtils.LessThanOrEqual(LogSurvivalFunction(x), logSurvival), Minimum, Maximum);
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

		if (NumericUtils.LessThanOrEqual(x, Minimum))
			return T.Zero;

		if (NumericUtils.GreaterThanOrEqual(x, Maximum))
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
		if (T.IsNaN(x) || NumericUtils.GreaterThan(x, Maximum))
			return T.NaN;

		if (NumericUtils.LessThan(x, Minimum))
			return T.NegativeInfinity;

		if (NumericUtils.AreEqual(x, Maximum))
			return T.PositiveInfinity;

		if (IsUniform)
			return -T.Log(Scale - x);

		if (NumericUtils.AreEqual(x, Minimum))
			return LogProbabilityDensity(x);

		var logRatio = LogMath.LogRatio(x, Scale);
		var logPower = P * logRatio;
		var logComplement = CalculateLogPowerComplement(logRatio, logPower);

		var threshold = Constants.LogAsymptoticTolerance;

		if (NumericUtils.GreaterThanOrEqual(logComplement, threshold) || NumericUtils.GreaterThanOrEqual(T.Log(Alpha) + logComplement, threshold) ||
			NumericUtils.GreaterThanOrEqual(T.Log(Beta) + logComplement, threshold))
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
