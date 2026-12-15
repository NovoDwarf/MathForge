using MathForge.Numerics.Exceptions;
using System.Numerics;
using MathForge.Distributions.Univariate.Continuous.Gamma;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.PowerLaw;

/// <summary>Generates random samples from the Yule–Simon distribution on positive integers.</summary>
public static class YuleSimonSampler
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static TInteger Sample<TInteger, TReal>(IRandom random, TReal rho)
		where TInteger : IBinaryInteger<TInteger>
		where TReal : IFloatingPointIeee754<TReal>
	{
		ArgumentNullException.ThrowIfNull(random);

		MathArgumentException.ThrowIfNotFinite(rho);
		MathArgumentException.ThrowIfNegativeOrZero(rho);

		var r = double.CreateChecked(rho);

		var e1 = ExponentialSampler.Sample<double>(random);
		var e2 = ExponentialSampler.Sample<double>(random);

		var w = e1 / r;
		var logDenominator = LogNegativeLogOneMinusExp(w);
		var logSample = Math.Log(e2) - logDenominator;

		if (logSample < 0.0)
			return TInteger.One;

		if (logSample > Math.Log(double.MaxValue))
			throw new OverflowException("Sample exceeds the numerical range.");

		var value = Math.Floor(Math.Exp(logSample));
		var integer = BigInteger.CreateChecked(value) + BigInteger.One;

		return TInteger.CreateChecked(integer);
	}

	private static double LogNegativeLogOneMinusExp(double x)
	{
		if (x > 36.0)
			return -x;

		var result = x < Math.Log(2.0)
			? -Math.Log(-double.ExpM1(-x))
			: -double.LogP1(-Math.Exp(-x));

		return Math.Log(result);
	}
}
