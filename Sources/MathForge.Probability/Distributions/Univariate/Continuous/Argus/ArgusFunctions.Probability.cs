using System.Numerics;
using MathForge.Numerical.RootFinding;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Continuous.Argus;

public sealed partial class ArgusFunctions<T> where T : IFloatingPointIeee754<T>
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

		if (NumericUtils.LessThanOrEqual(x, Minimum) || NumericUtils.GreaterThanOrEqual(x, Maximum))
			return T.NegativeInfinity;

		var y = x / Scale;
		var u = TransformToU(x);

		var z = Chi * u;

		return T.Log(y)
			   + T.Log(u)
			   - Fractions<T>.Half * z * z
			   - Numbers<T>.Three * _logRatio
			   - _logNormalization
			   - _logScale;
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

		return LogCumulativeFromT(TransformToT(x));
	}

	private T LogCumulativeFromT(T t)
	{
		switch (t)
		{
			case var candidate when NumericUtils.LessThanOrEqual(candidate, T.Zero): return T.Zero;
			case var candidate when NumericUtils.GreaterThanOrEqual(candidate, T.One): return T.NegativeInfinity;
			default:
			{
				var integral = Integrate(Weight, t, T.One);
				return T.Min(T.Zero, T.Log(integral) - _logNormalization);
			}
		}
	}

	#endregion

	#region Quantiles

	/// <summary>Returns the lower quantile at the requested probability.</summary>
	[Pure]
	public T Quantile(T p)
	{
		MathGuard.ThrowIfNotFinite(p);
		MathGuard.ThrowIfNegative(p);
		MathGuard.ThrowIfGreaterThan(p, T.One);

		if (NumericUtils.AreEqual(p, T.Zero))
			return Minimum;

		if (NumericUtils.AreEqual(p, T.One))
			return Maximum;

		if (IsLimit)
			return Scale * LimitQuantile(p);

		var useSurvival = NumericUtils.GreaterThan(p, Fractions<T>.Half);

		var target = useSurvival
			? T.LogP1(-p)
			: T.Log(p);

		var t = Bisection.Solve(
			useSurvival ? LogSurvivalFromT : LogCumulativeFromT,
			target,
			T.Zero,
			T.One,
			increasing: useSurvival,
			maxIterations: QuantileIterations);

		return TransformFromT(t);
	}

	private static T LimitQuantile(T p)
	{
		var q = T.Cbrt(T.One - p);
		return T.Sqrt(p) * T.Sqrt((T.One + q) / (T.One + q + q * q));
	}

	#endregion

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

		return LogSurvivalFromT(TransformToT(x));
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

		if (NumericUtils.AreEqual(x, Maximum))
			return T.PositiveInfinity;

		if (NumericUtils.LessThanOrEqual(x, Minimum))
			return T.NegativeInfinity;

		return LogProbabilityDensity(x) - LogSurvivalFunction(x);
	}

	/// <summary>Calculates the negative logarithm of the survival probability.</summary>
	[Pure]
	public T CumulativeHazardFunction(T x)
		=> -LogSurvivalFunction(x);

	#endregion
}
