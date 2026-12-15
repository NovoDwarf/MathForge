using MathForge.Numerics.Exceptions;
using MathForge.Numerical.SpecialFunctions.Gamma;

namespace MathForge.Distributions.Univariate.Discrete.PowerLaw;

/// <summary>Evaluates probability functions for the Yule–Simon distribution on positive integers.</summary>
public static class YuleSimonFunctions
{
	#region Probability Functions

	/// <summary>Evaluates the probability mass at the specified value.</summary>
	[Pure]
	public static double ProbabilityMass(double k, double rho) 
		=> Math.Exp(LogProbabilityMass(k, rho));

	/// <summary>Calculates the natural logarithm of the probability mass.</summary>
	[Pure]
	public static double LogProbabilityMass(double k, double rho)
	{
		MathArgumentException.ThrowIfNotFinite(rho);
		MathArgumentException.ThrowIfNegativeOrZero(rho);
		
		if (double.IsNaN(k))
			return double.NaN;

		if (k < 1.0 || !double.IsFinite(k) || k != Math.Floor(k))
			return double.NegativeInfinity;

		return Math.Log(rho) - Math.Log(k) + LogSurvival(k, rho);
	}

	/// <summary>Calculates P(X ≤ x).</summary>
	[Pure]
	public static double CumulativeDistribution(double k, double rho) 
		=> -double.ExpM1(LogSurvival(k, rho));

	#endregion

	#region Reliability

	/// <summary>Calculates the survival.</summary>
	[Pure]
	public static double Survival(double k, double rho) 
		=> Math.Exp(LogSurvival(k, rho));

	/// <summary>Calculates the natural logarithm of the survival.</summary>
	[Pure]
	public static double LogSurvival(double k, double rho)
	{
		MathArgumentException.ThrowIfNotFinite(rho);
		MathArgumentException.ThrowIfNegativeOrZero(rho);
		
		switch (k)
		{
			case double.NaN: return double.NaN;
			case < 1.0: return 0.0;
		}

		if (double.IsPositiveInfinity(k))
			return double.NegativeInfinity;

		k = Math.Floor(k);

		// S(k) = product(i / (i + rho)), i = 1..k.
		// Stable and inexpensive for small k.
		if (k <= 64.0)
		{
			var sum = 0.0;

			for (var i = 1; i <= (int)k; i++)
			{
				sum -= double.LogP1(rho / i);
			}

			return sum;
		}

		// S(k) = Gamma(k + 1) * Gamma(rho + 1)
		//        / Gamma(k + rho + 1).

		var result = LogGammaFunction.Calculate(rho + 1.0) - LogGammaRatioFunction.Calculate(k + 1.0, rho);

		return Math.Min(0.0, result);
	}

	#endregion
}
