using System.Numerics;
using MathForge.Distributions.Univariate.Continuous.Gamma;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.PowerLaw;

/// <summary>Generates random samples from the Yule–Simon distribution on positive integers.</summary>
public static class YuleSimonSampler<TReal> where TReal : IFloatingPointIeee754<TReal>
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static TInteger Sample<TInteger>(IRandom random, TReal rho) where TInteger : IBinaryInteger<TInteger>
	{
		MathGuard.ThrowIfNull(random);

		MathGuard.ThrowIfNotFinite(rho);
		MathGuard.ThrowIfNegativeOrZero(rho);

		var r = rho;

		var e1 = ExponentialSampler.Sample<TReal>(random);
		var e2 = ExponentialSampler.Sample<TReal>(random);

		var w = e1 / r;
		var logDenominator = LogNegativeLogOneMinusExp(w);
		var logSample = TReal.Log(e2) - logDenominator;

		if (NumericUtils.LessThan(logSample, TReal.Zero))
			return TInteger.One;

		MathGuard.ThrowIfGreaterThan(logSample, TReal.Log(TReal.BitDecrement(TReal.PositiveInfinity)), MathGuardExceptionKind.Overflow, null, "Sample exceeds the numerical range.");

		var value = TReal.Floor(TReal.Exp(logSample));
		var integer = BigInteger.CreateChecked(value) + BigInteger.One;

		return TInteger.CreateChecked(integer);
	}

	private static TReal LogNegativeLogOneMinusExp(TReal x)
	{
		if (NumericUtils.GreaterThan(x, TReal.CreateChecked(36)))
			return -x;

		var result = NumericUtils.LessThan(x, Logs<TReal>.NaturalTwo)
			? -TReal.Log(-TReal.ExpM1(-x))
			: -TReal.LogP1(-TReal.Exp(-x));

		return TReal.Log(result);
	}
}
