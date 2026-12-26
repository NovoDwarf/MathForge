using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Continuous.Wigner;

public sealed partial class WignerSemicircleFunctions<T>
	where T : IFloatingPointIeee754<T>
{
	#region Probability Functions

	/// <summary>Evaluates the probability density.</summary>
	[Pure]
	public T ProbabilityDensity(T x)
	{
		return T.Exp(LogProbabilityDensity(x));
	}

	/// <summary>Calculates the natural logarithm of the probability density.</summary>
	[Pure]
	public T LogProbabilityDensity(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, Minimum) || NumericUtils.GreaterThanOrEqual(x, Maximum))
			return T.NegativeInfinity;

		if (NumericUtils.AreEqual(x, T.Zero))
			return _logPeakDensity;

		// f(x) = 2 / (pi * R) * sqrt(1 - (x/R)^2).
		//
		// Factor the expression under the square root:
		//
		// 1 - (x/R)^2 =
		// (1 - abs(x)/R) * (1 + abs(x)/R).

		var absolute = T.Abs(x);

		var logDistance =
			T.Log(Radius - absolute) - _logRadius;

		var logSum =
			T.LogP1(absolute / Radius);

		return _logPeakDensity
			   + Fractions<T>.Half * (logDistance + logSum);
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

		if (NumericUtils.AreEqual(x, T.Zero))
			return Fractions<T>.Half;

		return NumericUtils.LessThan(x, T.Zero)
			? T.Exp(EvaluateLogTail(-x))
			: -T.ExpM1(EvaluateLogTail(x));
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

		if (NumericUtils.AreEqual(x, T.Zero))
			return -LogTwo;

		return NumericUtils.LessThan(x, T.Zero)
			? EvaluateLogTail(-x)
			: T.LogP1(-T.Exp(EvaluateLogTail(x)));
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
			return T.Zero;

		return Denormalize(
			StandardWignerSemicircleFunctions<T>.Quantile(p));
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

		if (NumericUtils.AreEqual(x, T.Zero))
			return Fractions<T>.Half;

		return NumericUtils.GreaterThan(x, T.Zero)
			? T.Exp(EvaluateLogTail(x))
			: -T.ExpM1(EvaluateLogTail(-x));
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

		if (NumericUtils.AreEqual(x, T.Zero))
			return -LogTwo;

		return NumericUtils.GreaterThan(x, T.Zero)
			? EvaluateLogTail(x)
			: T.LogP1(-T.Exp(EvaluateLogTail(-x)));
	}

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public T HazardFunction(T x)
	{
		return T.Exp(LogHazardFunction(x));
	}

	/// <summary>Calculates the natural logarithm of the hazard function.</summary>
	[Pure]
	public T LogHazardFunction(T x)
	{
		if (T.IsNaN(x) || NumericUtils.GreaterThan(x, Maximum))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, Minimum))
			return T.NegativeInfinity;

		if (NumericUtils.AreEqual(x, Maximum))
			return T.PositiveInfinity;

		if (NumericUtils.GreaterThan(x, T.Zero))
		{
			var distance = Radius - x;
			var delta = distance / Radius;

			if (NumericUtils.LessThan(delta, TailExpansionThreshold))
			{
				// Near the upper boundary:
				//
				// h(x) =
				// 3 / (2 * (R - x))
				// * sqrt(1 - delta/2) / correction(delta).

				return T.Log(Fractions<T>.ThreeHalves)
					   - T.Log(distance)
					   + Fractions<T>.Half * T.LogP1(-Fractions<T>.Half * delta)
					   - T.LogP1(
						   EvaluateTailCorrection(delta));
			}
		}

		return LogProbabilityDensity(x)
			   - LogSurvivalFunction(x);
	}

	/// <summary>Calculates the negative logarithm of the survival probability.</summary>
	[Pure]
	public T CumulativeHazardFunction(T x)
	{
		return -LogSurvivalFunction(x);
	}

	#endregion
}
