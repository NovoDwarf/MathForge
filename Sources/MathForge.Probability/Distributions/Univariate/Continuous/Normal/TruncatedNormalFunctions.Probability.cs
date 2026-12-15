using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Continuous.Normal;

public sealed partial class TruncatedNormalFunctions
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

		if (x < Minimum || x > Maximum || double.IsInfinity(x))
			return double.NegativeInfinity;

		return _functions.LogProbabilityDensity(Standardize(x)) - _logScale;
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

		return _functions.LogCumulativeDistribution(Standardize(x));
	}

	#endregion

	/// <summary>Returns the lower quantile at the requested probability.</summary>
	[Pure]
	public double Quantile(double p)
	{
		MathArgumentException.ThrowIfNotFinite(p);
		MathArgumentException.ThrowIfNotInRange(p, ProbabilityInterval);

		switch (p)
		{
			case 0.0: return Minimum;
			case 1.0: return Maximum;
		}

		if (IsSymmetric && p == 0.5)
			return Location;

		return Math.Clamp(Destandardize(_functions.Quantile(p)), Minimum, Maximum);
	}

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

		return _functions.LogSurvivalFunction(Standardize(x));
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

		if (x < Minimum || double.IsNegativeInfinity(x))
			return double.NegativeInfinity;

		if (x == Maximum)
			return double.PositiveInfinity;

		return _functions.LogHazardFunction(Standardize(x)) - _logScale;
	}

	/// <summary>Calculates the negative logarithm of the survival probability.</summary>
	[Pure]
	public double CumulativeHazardFunction(double x) 
		=> -LogSurvivalFunction(x);

	#endregion
}
