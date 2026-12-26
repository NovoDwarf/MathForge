using MathForge.Numerics.Exceptions;
using System.Numerics;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.Poisson;

/// <summary>Generates random samples from the difference of two independent Poisson counts.</summary>
public static class SkellamSampler
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static TInteger Sample<TInteger, TReal>(IRandom random, TReal mu1, TReal mu2)
		where TInteger : IBinaryInteger<TInteger>, ISignedNumber<TInteger>
		where TReal : IFloatingPointIeee754<TReal>
	{
		MathGuard.ThrowIfNull(random);

		var first = PoissonSampler<TReal>.Sample<BigInteger>(random, mu1);
		var second = PoissonSampler<TReal>.Sample<BigInteger>(random, mu2);

		return TInteger.CreateChecked(first - second);
	}
}
