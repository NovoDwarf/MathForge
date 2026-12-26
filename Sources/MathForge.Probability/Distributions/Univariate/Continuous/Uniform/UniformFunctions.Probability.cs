using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Continuous.Uniform;

public sealed partial class UniformFunctions<T> where T : IFloatingPointIeee754<T>
{
	#region Probability Functions

	/// <summary>Evaluates the probability density.</summary>
	[Pure]
	public T ProbabilityDensity(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThan(x, Minimum) || NumericUtils.GreaterThan(x, Maximum))
			return T.Zero;

		if (T.IsFinite(Width))
			return T.One / Width;

		return T.Exp(-_logWidth);
	}

	/// <summary>Calculates the natural logarithm of the probability density.</summary>
	[Pure]
	public T LogProbabilityDensity(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThan(x, Minimum) || NumericUtils.GreaterThan(x, Maximum))
			return T.NegativeInfinity;

		return -_logWidth;
	}

	/// <summary>Calculates P(X ≤ x).</summary>
	[Pure]
	public T CumulativeDistribution(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, Minimum))
			return T.Zero;

		if (NumericUtils.GreaterThanOrEqual(x, Maximum))
			return T.One;

		if (T.IsFinite(Width))
			return (x - Minimum) / Width;

		var numerator = x * Fractions<T>.Half - Minimum * Fractions<T>.Half;
		var denominator = Maximum * Fractions<T>.Half - Minimum * Fractions<T>.Half;

		return numerator / denominator;
	}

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

		if (NumericUtils.LessThanOrEqual(x, Mean))
			return T.Min(T.Zero, CalculateLogDistance(x, Minimum) - _logWidth);
		
		var logSurvival = CalculateLogDistance(Maximum, x) - _logWidth;
		return T.LogP1(-T.Exp(logSurvival));

	}

	#endregion

	/// <summary>Returns the lower quantile at the requested probability.</summary>
	[Pure]
	public T Quantile(T p)
	{
		MathGuard.ThrowIfNotFinite(p);
		MathGuard.ThrowIfNotInRange(p, ProbabilityInterval);

		if (NumericUtils.AreEqual(p, T.Zero))
			return Minimum;

		if (NumericUtils.AreEqual(p, T.One))
			return Maximum;

		if (NumericUtils.AreEqual(p, Fractions<T>.Half))
			return Mean;

		if (IsStandard)
			return p;

		return T.Lerp(Minimum, Maximum, p);
	}

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public T SurvivalFunction(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, Minimum))
			return T.One;

		if (NumericUtils.GreaterThanOrEqual(x, Maximum))
			return T.Zero;

		if (T.IsFinite(Width))
			return (Maximum - x) / Width;

		var numerator = Maximum * Fractions<T>.Half - x * Fractions<T>.Half;
		var denominator = Maximum * Fractions<T>.Half - Minimum * Fractions<T>.Half;

		return numerator / denominator;
	}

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

		if (NumericUtils.GreaterThanOrEqual(x, Mean)) return T.Min(T.Zero, CalculateLogDistance(Maximum, x) - _logWidth);
		
		var logCumulative = CalculateLogDistance(x, Minimum) - _logWidth;
		return T.LogP1(-T.Exp(logCumulative));
	}

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public T HazardFunction(T x)
	{
		if (T.IsNaN(x) || NumericUtils.GreaterThan(x, Maximum))
			return T.NaN;

		if (NumericUtils.LessThan(x, Minimum))
			return T.Zero;

		if (NumericUtils.AreEqual(x, Maximum))
			return T.PositiveInfinity;

		var distance = Maximum - x;

		if (T.IsFinite(distance))
			return T.One / distance;

		return T.Exp(-CalculateLogDistance(Maximum, x));
	}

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

		return -CalculateLogDistance(Maximum, x);
	}

	/// <summary>Calculates the negative logarithm of the survival probability.</summary>
	[Pure]
	public T CumulativeHazardFunction(T x)
		=> -LogSurvivalFunction(x);

	#endregion
}
