using System.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.Benford;

/// <summary>Generates random samples from the leading nonzero digit in a given radix under Benford’s law.</summary>
public static class BenfordSampler
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static TInteger Sample<TInteger, T>(IRandom random, int radix = 10)
		where TInteger : IBinaryInteger<TInteger>
		where T : IFloatingPointIeee754<T>
	{
		ArgumentNullException.ThrowIfNull(random);
		MathArgumentException.ThrowIfLessThan(radix, 2);

		if (radix == 2)
			return TInteger.One;

		var u = random.NextFloatingPoint<T>();
		var value = T.Floor(T.Exp(u * T.Log(T.CreateChecked(radix))));

		value = T.Clamp(value, T.One, T.CreateChecked(radix) - T.One);

		return TInteger.CreateChecked(value);
	}
}
