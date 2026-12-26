using System.Numerics;
using MathForge.Numerical.RootFinding;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Continuous.Normal;

public sealed partial class StandardTruncatedNormalFunctions<T> where T : IFloatingPointIeee754<T>, IMinMaxValue<T>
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

		if (NumericUtils.LessThan(x, Minimum) || NumericUtils.GreaterThan(x, Maximum) || T.IsInfinity(x))
			return T.NegativeInfinity;

		if (NumericUtils.AreEqual(x, Minimum))
			return _logLowerDensity;

		if (NumericUtils.AreEqual(x, Maximum))
			return _logUpperDensity;

		return StandardNormalFunctions.LogProbabilityDensity(x) - LogNormalization;
	}

	/// <summary>Calculates the cumulative distribution function.</summary>
	[Pure]
	public T CumulativeDistribution(T x)
		=> T.Exp(LogCumulativeDistribution(x));

	/// <summary>
	/// Calculates the logarithmic cumulative distribution function.
	/// </summary>
	[Pure]
	public T LogCumulativeDistribution(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, Minimum))
			return T.NegativeInfinity;

		if (NumericUtils.GreaterThanOrEqual(x, Maximum))
			return T.Zero;

		if (IsUntruncated)
			return StandardNormalFunctions.LogCumulativeDistribution(x);

		if (IsSymmetric && T.IsZero(x))
			return Logs<T>.NegativeNaturalTwo;

		var lower = EvaluateLogIntervalProbability(Minimum, x);

		if (NumericUtils.LessThanOrEqual(lower, Logs<T>.NegativeNaturalTwo))
			return lower;

		var upper = EvaluateLogIntervalProbability(x, Maximum);

		return LogMath.LogOneMinusExp(upper);
	}

	/// <summary>
	/// Calculates the logarithmic probability of a subinterval
	/// relative to the truncation interval.
	/// </summary>
	private T EvaluateLogIntervalProbability(T lower, T upper)
		=> T.Min(T.Zero, StandardNormalFunctions.LogIntervalProbability(lower, upper) - LogNormalization);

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

		if (IsSymmetric && NumericUtils.AreEqual(p, Fractions<T>.Half))
			return T.Zero;

		if (IsUntruncated)
			return StandardNormalFunctions.Quantile(p);

		var upperTail = NumericUtils.GreaterThan(p, Fractions<T>.Half);

		var target = upperTail
			? T.LogP1(-p)
			: T.Log(p);

		bool Reached(T x)
		{
			return upperTail
				? NumericUtils.LessThanOrEqual(LogSurvivalFunction(x), target)
				: NumericUtils.GreaterThanOrEqual(LogCumulativeDistribution(x), target);
		}

		var lower = IsLowerBounded
			? Minimum
			: T.Min(-T.One, Maximum - T.One);

		var upper = IsUpperBounded
			? Maximum
			: T.Max(T.One, Minimum + T.One);

		lower = T.Max(lower, T.MinValue);
		upper = T.Min(upper, T.BitDecrement(T.PositiveInfinity));

		while (!IsLowerBounded && Reached(lower))
		{
			var next = T.Max(T.MinValue, lower * Numbers<T>.Two);

			if (NumericUtils.AreEqual(next, lower))
				return lower;

			lower = next;
		}

		while (!IsUpperBounded && !Reached(upper))
		{
			var next = T.Min(
				T.BitDecrement(T.PositiveInfinity),
				upper * Numbers<T>.Two);

			if (NumericUtils.AreEqual(next, upper))
				return T.PositiveInfinity;

			upper = next;
		}

		return Bisection.LowerBoundRepresentable(Reached, lower, upper);
	}

	#region Reliability

	/// <summary>Calculates the survival function.</summary>
	[Pure]
	public T SurvivalFunction(T x)
		=> T.Exp(LogSurvivalFunction(x));

	/// <summary>Calculates the logarithmic survival function.</summary>
	[Pure]
	public T LogSurvivalFunction(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, Minimum))
			return T.Zero;

		if (NumericUtils.GreaterThanOrEqual(x, Maximum))
			return T.NegativeInfinity;

		if (IsUntruncated)
			return StandardNormalFunctions.LogSurvivalFunction(x);

		if (IsSymmetric && T.IsZero(x))
			return Logs<T>.NegativeNaturalTwo;

		var upper = EvaluateLogIntervalProbability(x, Maximum);

		if (NumericUtils.LessThanOrEqual(upper, Logs<T>.NegativeNaturalTwo))
			return upper;

		var lower = EvaluateLogIntervalProbability(Minimum, x);

		return LogMath.LogOneMinusExp(lower);
	}

	/// <summary>Calculates the hazard rate.</summary>
	[Pure]
	public T HazardFunction(T x)
		=> T.Exp(LogHazardFunction(x));

	/// <summary>Calculates the logarithmic hazard rate.</summary>
	[Pure]
	public T LogHazardFunction(T x)
	{
		if (T.IsNaN(x) || NumericUtils.GreaterThan(x, Maximum))
			return T.NaN;

		if (NumericUtils.LessThan(x, Minimum) || T.IsNegativeInfinity(x))
			return T.NegativeInfinity;

		if (NumericUtils.AreEqual(x, Maximum))
			return T.PositiveInfinity;

		if (!IsUpperBounded)
			return StandardNormalFunctions.LogHazardFunction(x);

		return StandardNormalFunctions.LogProbabilityDensity(x) - StandardNormalFunctions.LogIntervalProbability(x, Maximum);
	}

	/// <summary>Calculates the cumulative hazard function.</summary>
	[Pure]
	public T CumulativeHazardFunction(T x)
		=> -LogSurvivalFunction(x);

	#endregion
}
