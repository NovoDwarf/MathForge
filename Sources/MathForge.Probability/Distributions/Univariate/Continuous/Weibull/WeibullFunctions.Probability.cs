using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Continuous.Weibull;

public sealed partial class WeibullFunctions<T>
	where T : IFloatingPointIeee754<T>
{
	#region Probability Functions

	/// <summary>Calculates the probability density.</summary>
	[Pure]
	public T ProbabilityDensity(T x)
		=> T.Exp(LogProbabilityDensity(x));

	/// <summary>Calculates the logarithmic probability density.</summary>
	[Pure]
	public T LogProbabilityDensity(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThan(x, T.Zero) || T.IsPositiveInfinity(x))
			return T.NegativeInfinity;

		if (IsExponential)
			return -_logScale - x / Scale;

		if (T.IsZero(x))
			return NumericUtils.LessThan(Shape, T.One) ? T.PositiveInfinity : T.NegativeInfinity;

		var logRatio = CalculateLogScaleRatio(x);
		var logPower = Shape * logRatio;
		var power = T.Exp(logPower);

		if (T.IsPositiveInfinity(power))
			return T.NegativeInfinity;

		return T.FusedMultiplyAdd(Shape - T.One, logRatio, _logShape - _logScale) - power;
	}

	/// <summary>Calculates the cumulative distribution function.</summary>
	[Pure]
	public T CumulativeDistribution(T x)
		=> -T.ExpM1(-CumulativeHazardFunction(x));

	/// <summary>
	/// Calculates the logarithmic cumulative distribution function.
	/// </summary>
	[Pure]
	public T LogCumulativeDistribution(T x)
	{
		var logHazard = LogCumulativeHazardFunction(x);

		if (T.IsNaN(logHazard))
			return T.NaN;

		if (T.IsNegativeInfinity(logHazard))
			return T.NegativeInfinity;

		if (T.IsPositiveInfinity(logHazard))
			return T.Zero;

		var hazard = T.Exp(logHazard);

		if (T.IsZero(hazard))
			return logHazard;

		if (NumericUtils.GreaterThan(hazard, Constants.SmallHazardThreshold))
			return LogMath.LogOneMinusExp(-hazard);

		var correction = T.FusedMultiplyAdd( hazard / Constants.TwentyFour, hazard, -Fractions<T>.Half * hazard);
		return logHazard + correction;

	}

	#endregion

	/// <summary>Calculates the quantile of the distribution.</summary>
	[Pure]
	public T Quantile(T p)
	{
		MathGuard.ThrowIfNotProbability(p);

		if (T.IsZero(p))
			return Minimum;

		if (NumericUtils.AreEqual(p, T.One))
			return Maximum;

		return TransformExponential(-T.LogP1(-p));
	}

	#region Reliability

	/// <summary>Calculates the survival function.</summary>
	[Pure]
	public T SurvivalFunction(T x)
		=> T.Exp(LogSurvivalFunction(x));

	/// <summary>Calculates the logarithmic survival function.</summary>
	[Pure]
	public T LogSurvivalFunction(T x)
		=> -CumulativeHazardFunction(x);

	/// <summary>Calculates the hazard rate.</summary>
	[Pure]
	public T HazardFunction(T x)
		=> T.Exp(LogHazardFunction(x));

	/// <summary>Calculates the logarithmic hazard rate.</summary>
	[Pure]
	public T LogHazardFunction(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThan(x, T.Zero))
			return T.NegativeInfinity;

		if (IsExponential)
			return -_logScale;

		if (T.IsZero(x))
			return NumericUtils.LessThan(Shape, T.One) ? T.PositiveInfinity : T.NegativeInfinity;

		if (T.IsPositiveInfinity(x))
			return NumericUtils.LessThan(Shape, T.One) ? T.NegativeInfinity : T.PositiveInfinity;

		return T.FusedMultiplyAdd(Shape - T.One, CalculateLogScaleRatio(x), _logShape - _logScale);
	}

	/// <summary>Calculates the cumulative hazard function.</summary>
	[Pure]
	public T CumulativeHazardFunction(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, T.Zero))
			return T.Zero;

		return IsExponential ? x / Scale : T.Exp(LogCumulativeHazardFunction(x));
	}

	/// <summary>
	/// Calculates the logarithmic cumulative hazard function.
	/// </summary>
	[Pure]
	public T LogCumulativeHazardFunction(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, T.Zero))
			return T.NegativeInfinity;

		if (T.IsPositiveInfinity(x))
			return T.PositiveInfinity;

		return Shape * CalculateLogScaleRatio(x);
	}

	#endregion
}
