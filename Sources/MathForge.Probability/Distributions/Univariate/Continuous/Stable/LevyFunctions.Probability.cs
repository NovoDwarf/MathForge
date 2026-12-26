using System.Numerics;
using MathForge.Distributions.Univariate.Continuous.Normal;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Continuous.Stable;

public sealed partial class LevyFunctions<T> where T : IFloatingPointIeee754<T>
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

		if (NumericUtils.LessThanOrEqual(x, Location) || T.IsPositiveInfinity(x))
			return T.NegativeInfinity;

		var logDistance = CalculateLogDistance(x);
		var ratio = T.Exp(_logScale - logDistance);

		return _logDensityNormalization - Fractions<T>.ThreeHalves * logDistance - Fractions<T>.Half * ratio;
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

		if (NumericUtils.LessThanOrEqual(x, Location))
			return T.NegativeInfinity;

		if (T.IsPositiveInfinity(x))
			return T.Zero;

		var logArgument = CalculateLogNormalArgument(x);

		if (NumericUtils.LessThan(logArgument, -T.One))
			return T.LogP1(-T.Exp(EvaluateLogSurvival(logArgument)));

		var argument = T.Exp(logArgument);

		return T.Min(T.Zero, Logs<T>.NaturalTwo + StandardNormalFunctions.LogSurvivalFunction(argument));
	}

	#endregion

	/// <summary>Returns the lower quantile at the requested probability.</summary>
	[Pure]
	public T Quantile(T p)
	{
		MathGuard.ThrowIfNotFinite(p);
		MathGuard.ThrowIfNotInRange(p, ProbabilityInterval);

		if (NumericUtils.AreEqual(p, T.Zero))
			return Location;

		if (NumericUtils.AreEqual(p, T.One))
			return T.PositiveInfinity;

		if (NumericUtils.AreEqual(p, Fractions<T>.Half))
			return Median;

		// Near p = 1, use the inverse of the small central
		// probability instead of subtracting nearly equal values.
		var complement = T.One - p;

		if (NumericUtils.LessThan(complement, T.CreateChecked(1e-5)))
		{
			var squared = complement * complement;
			var z = complement * T.Sqrt(T.Pi / Numbers<T>.Two) * (T.One + T.Pi * squared / Numbers<T>.Twelve);

			return TransformNormal(z);
		}

		var halfProbability = p * Fractions<T>.Half;

		if (NumericUtils.AreEqual(halfProbability, T.Zero))
		{
			// p / 2 underflows for the smallest positive value.
			var logProbability = T.Log(p) - Logs<T>.NaturalTwo;
			return TransformNormal(InverseLogNormalSurvival(logProbability));
		}

		var normalQuantile = StandardNormalFunctions.Quantile(halfProbability);
		return TransformNormal(normalQuantile);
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

		if (NumericUtils.LessThanOrEqual(x, Location))
			return T.Zero;

		if (T.IsPositiveInfinity(x))
			return T.NegativeInfinity;

		return EvaluateLogSurvival(CalculateLogNormalArgument(x));
	}

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public T HazardFunction(T x) 
		=> T.Exp(LogHazardFunction(x));

	/// <summary>Calculates the natural logarithm of the hazard function.</summary>
	[Pure]
	public T LogHazardFunction(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, Location) || T.IsPositiveInfinity(x))
			return T.NegativeInfinity;

		var logDistance = CalculateLogDistance(x);

		var logArgument =
			Fractions<T>.Half * (_logScale - logDistance);

		// For small z, cancel the common factor z analytically.
		//
		// h(x) = exp(-z² / 2) / (2 * distance * R(z)),
		//
		// R(z) = 1 - z² / 6 + z⁴ / 40 - z⁶ / 336 + ...

		if (!(NumericUtils.LessThan(logArgument, -Numbers<T>.Four)))
			return LogProbabilityDensity(x) - EvaluateLogSurvival(logArgument);

		var squared = T.Exp(Numbers<T>.Two * logArgument);
		var correction = EvaluateSurvivalCorrection(squared);

		return -Logs<T>.NaturalTwo - logDistance - Fractions<T>.Half * squared - T.LogP1(correction);
	}

	/// <summary>Calculates the negative logarithm of the survival probability.</summary>
	[Pure]
	public T CumulativeHazardFunction(T x) 
		=> -LogSurvivalFunction(x);

	#endregion
}
