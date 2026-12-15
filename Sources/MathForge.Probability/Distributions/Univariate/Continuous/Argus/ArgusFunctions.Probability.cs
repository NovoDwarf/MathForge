using MathForge.Numerical.RootFinding;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Continuous.Argus;

public sealed partial class ArgusFunctions
{
	#region Probability Functions

	/// <summary>Evaluates the probability density.</summary>
	[Pure]
	public double ProbabilityDensity(double x)
		=> Math.Exp(LogProbabilityDensity(x));

	/// <summary>Calculates the natural logarithm of the probability density.</summary>
	[Pure]
	public double LogProbabilityDensity(double x)
	{
		if (double.IsNaN(x))
			return double.NaN;

		if (x <= Minimum || x >= Maximum)
			return double.NegativeInfinity;

		var y = x / Scale;
		var u = TransformToU(x);

		var z = Chi * u;

		return Math.Log(y)
			   + Math.Log(u)
			   - 0.5 * z * z
			   - 3.0 * _logRatio
			   - _logNormalization
			   - _logScale;
	}

	/// <summary>Calculates P(X ≤ x).</summary>
	[Pure]
	public double CumulativeDistribution(double x)
		=> Math.Exp(LogCumulativeDistribution(x));

	/// <summary>Calculates the natural logarithm of the cumulative distribution.</summary>
	[Pure]
	public double LogCumulativeDistribution(double x)
	{
		if (double.IsNaN(x))
			return double.NaN;

		if (x <= Minimum)
			return double.NegativeInfinity;

		if (x >= Maximum)
			return 0.0;

		return LogCumulativeFromT(TransformToT(x));
	}

	private double LogCumulativeFromT(double t)
	{
		switch (t)
		{
			case <= 0.0: return 0.0;
			case >= 1.0: return double.NegativeInfinity;
			default:
			{
				var integral = Integrate(Weight, t, 1.0);
				return Math.Min(0.0, Math.Log(integral) - _logNormalization);
			}
		}
	}

	#endregion

	#region Quantiles

	/// <summary>Returns the lower quantile at the requested probability.</summary>
	[Pure]
	public double Quantile(double p)
	{
		MathArgumentException.ThrowIfNotFinite(p);
		MathArgumentException.ThrowIfNegative(p);
		MathArgumentException.ThrowIfGreaterThan(p, 1.0);

		switch (p)
		{
			case 0.0: return Minimum;
			case 1.0: return Maximum;
		}

		if (IsLimit)
			return Scale * LimitQuantile(p);

		var useSurvival = p > 0.5;

		var target = useSurvival
			? double.LogP1(-p)
			: Math.Log(p);

		var t = Bisection.Solve(
			useSurvival ? LogSurvivalFromT : LogCumulativeFromT,
			target,
			0.0,
			1.0,
			increasing: useSurvival,
			maxIterations: QuantileIterations);

		return TransformFromT(t);
	}

	private static double LimitQuantile(double p)
	{
		var q = Math.Cbrt(1.0 - p);

		return Math.Sqrt(p) * Math.Sqrt((1.0 + q) / (1.0 + q + q * q));
	}

	#endregion

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public double SurvivalFunction(double x)
		=> Math.Exp(LogSurvivalFunction(x));

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public double LogSurvivalFunction(double x)
	{
		if (double.IsNaN(x))
			return double.NaN;

		if (x <= Minimum)
			return 0.0;

		if (x >= Maximum)
			return double.NegativeInfinity;

		return LogSurvivalFromT(TransformToT(x));
	}

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public double HazardFunction(double x)
		=> Math.Exp(LogHazardFunction(x));

	/// <summary>Calculates the natural logarithm of the hazard function.</summary>
	[Pure]
	public double LogHazardFunction(double x)
	{
		if (double.IsNaN(x) || x > Maximum)
			return double.NaN;

		if (x == Maximum)
			return double.PositiveInfinity;

		if (x <= Minimum)
			return double.NegativeInfinity;

		return LogProbabilityDensity(x) - LogSurvivalFunction(x);
	}

	/// <summary>Calculates the negative logarithm of the survival probability.</summary>
	[Pure]
	public double CumulativeHazardFunction(double x)
		=> -LogSurvivalFunction(x);

	#endregion
}
