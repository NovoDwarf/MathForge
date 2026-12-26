using System.Numerics;
using MathForge.Numerical.SpecialFunctions.Gamma;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Discrete.PowerLaw;

/// <summary>Evaluates probability functions for the Yule–Simon distribution on positive integers.</summary>
public static class YuleSimonFunctions<TReal> where TReal : IFloatingPointIeee754<TReal>
{
	#region Probability Functions

	/// <summary>Evaluates the probability mass at the specified value.</summary>
	[Pure]
	public static TReal ProbabilityMass(TReal k, TReal rho)
		=> TReal.Exp(LogProbabilityMass(k, rho));

	/// <summary>Calculates the natural logarithm of the probability mass.</summary>
	[Pure]
	public static TReal LogProbabilityMass(TReal k, TReal rho)
	{
		MathGuard.ThrowIfNotFinite(rho);
		MathGuard.ThrowIfNegativeOrZero(rho);

		if (TReal.IsNaN(k))
			return TReal.NaN;

		if (NumericUtils.LessThan(k, TReal.One) || !TReal.IsFinite(k) || !NumericUtils.AreEqual(k, TReal.Floor(k)))
			return TReal.NegativeInfinity;

		return TReal.Log(rho) - TReal.Log(k) + LogSurvival(k, rho);
	}

	/// <summary>Calculates P(X ≤ x).</summary>
	[Pure]
	public static TReal CumulativeDistribution(TReal k, TReal rho)
		=> -TReal.ExpM1(LogSurvival(k, rho));

	#endregion

	#region Reliability

	/// <summary>Calculates the survival.</summary>
	[Pure]
	public static TReal Survival(TReal k, TReal rho)
		=> TReal.Exp(LogSurvival(k, rho));

	/// <summary>Calculates the natural logarithm of the survival.</summary>
	[Pure]
	public static TReal LogSurvival(TReal k, TReal rho)
	{
		MathGuard.ThrowIfNotFinite(rho);
		MathGuard.ThrowIfNegativeOrZero(rho);

		if (TReal.IsNaN(k))
			return TReal.NaN;

		if (NumericUtils.LessThan(k, TReal.One))
			return TReal.Zero;

		if (TReal.IsPositiveInfinity(k))
			return TReal.NegativeInfinity;

		k = TReal.Floor(k);

		// S(k) = product(i / (i + rho)), i = 1..k.
		// Stable and inexpensive for small k.
		if (NumericUtils.LessThanOrEqual(k, TReal.CreateChecked(64)))
		{
			var sum = TReal.Zero;

			for (var i = 1; i <= int.CreateChecked(k); i++)
				sum -= TReal.LogP1(rho / TReal.CreateChecked(i));
			
			return sum;
		}

		// S(k) = Gamma(k + 1) * Gamma(rho + 1)
		//        / Gamma(k + rho + 1).

		var result = LogGammaFunction.Calculate(rho + TReal.One) - LogGammaRatioFunction.Calculate(k + TReal.One, rho);
		return TReal.Min(TReal.Zero, result);
	}

	#endregion
}
