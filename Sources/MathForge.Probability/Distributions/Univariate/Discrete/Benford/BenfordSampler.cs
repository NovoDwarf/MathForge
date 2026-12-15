using System.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.Benford;

/// <summary>Generates random samples from the leading nonzero digit in a given radix under Benford’s law.</summary>
public static class BenfordSampler
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static TInteger Sample<TInteger>(IRandom random, int radix = 10) where TInteger : IBinaryInteger<TInteger>
	{
		ArgumentNullException.ThrowIfNull(random);
		MathArgumentException.ThrowIfLessThan(radix, 2);

		if (radix == 2)
			return TInteger.One;

		var u = random.NextDouble();
		var value = Math.Floor(Math.Exp(u * Math.Log(radix)));

		value = Math.Clamp(value, 1.0, radix - 1.0);

		return TInteger.CreateChecked(value);
	}
}
