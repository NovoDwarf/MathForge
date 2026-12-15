using MathForge.Numerics.Exceptions;
using System.Numerics;
using MathForge.Random.Abstractions;
using MathForge.Sampling;

namespace MathForge.Distributions.Univariate.Discrete.PowerLaw;

/// <summary>Generates random samples from the zeta distribution on positive integers.</summary>
public static class ZetaSampler
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static TInteger Sample<TInteger, TReal>(IRandom random, TReal s)
		where TInteger : IBinaryInteger<TInteger>
		where TReal : IFloatingPointIeee754<TReal>
	{
		ArgumentNullException.ThrowIfNull(random);

		MathArgumentException.ThrowIfNotFinite(s);
		MathArgumentException.ThrowIfLessThanOrEqual(s, TReal.One);

		var exponent = double.CreateChecked(s) - 1.0;
		var logB = exponent * Math.Log(2.0);
		var logOneMinusInverseB = Math.Log(-double.ExpM1(-logB));

		while (true)
		{
			var u = UniformSampler.NextOpenUnit(random);
			var v = UniformSampler.NextOpenUnit(random);

			var logCandidate = -Math.Log(u) / exponent;

			if (logCandidate > Math.Log(double.MaxValue))
				throw new OverflowException("Sample exceeds the numerical range.");

			var x = Math.Floor(Math.Exp(logCandidate));

			if (x < 1.0)
				continue;

			var logT = exponent * double.LogP1(1.0 / x);
			var logAcceptance = Math.Log(x) + Math.Log(-double.ExpM1(-logT)) - logOneMinusInverseB;

			if (Math.Log(v) <= logAcceptance)
				return TInteger.CreateChecked(x);
		}
	}
}
