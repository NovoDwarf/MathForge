using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Sampling;

namespace MathForge.Distributions.Univariate.Discrete.PowerLaw;

/// <summary>Generates random samples from the zeta distribution on positive integers.</summary>
public static class ZetaSampler<TReal> where TReal : IFloatingPointIeee754<TReal>
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static TInteger Sample<TInteger>(IRandom random, TReal s)
		where TInteger : IBinaryInteger<TInteger>
	{
		MathGuard.ThrowIfNull(random);

		MathGuard.ThrowIfNotFinite(s);
		MathGuard.ThrowIfLessThanOrEqual(s, TReal.One);

		var exponent = s - TReal.One;
		var logB = exponent * Logs<TReal>.NaturalTwo;
		var logOneMinusInverseB = TReal.Log(-TReal.ExpM1(-logB));

		while (true)
		{
			var u = UniformSampler.NextOpenUnit<TReal>(random);
			var v = UniformSampler.NextOpenUnit<TReal>(random);

			var logCandidate = -TReal.Log(u) / exponent;

			MathGuard.ThrowIfGreaterThan(logCandidate, TReal.Log(TReal.BitDecrement(TReal.PositiveInfinity)), MathGuardExceptionKind.Overflow, null, "Sample exceeds the numerical range.");

			var x = TReal.Floor(TReal.Exp(logCandidate));

			if (NumericUtils.LessThan(x, TReal.One))
				continue;

			var logT = exponent * TReal.LogP1(TReal.One / x);
			var logAcceptance = TReal.Log(x) + TReal.Log(-TReal.ExpM1(-logT)) - logOneMinusInverseB;

			if (NumericUtils.LessThanOrEqual(TReal.Log(v), logAcceptance))
				return TInteger.CreateChecked(x);
		}
	}
}
