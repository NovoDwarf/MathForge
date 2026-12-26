using System.Numerics;
using MathForge.Distributions.Univariate.Discrete.Binomial;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.Rademacher;

/// <summary>Generates random samples from a variable taking values −1 and 1.</summary>
public static class RademacherSampler
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static TInteger Sample<TInteger>(IRandom random) where TInteger : IBinaryInteger<TInteger>, ISignedNumber<TInteger>
	{
		MathGuard.ThrowIfNull(random);

		return (random.NextUInt64() & 1UL) == 0
			? TInteger.NegativeOne
			: TInteger.One;
	}

	/// <summary>Draws a sample using the supplied random source.</summary>
	public static TInteger Sample<TInteger, TReal>(IRandom random, TReal probability)
		where TInteger : IBinaryInteger<TInteger>, ISignedNumber<TInteger>
		where TReal : IFloatingPointIeee754<TReal>
	{
		MathGuard.ThrowIfNull(random);

		MathGuard.ThrowIfNotProbability(probability);

		if (NumericUtils.AreEqual(probability, TReal.Zero))
			return TInteger.NegativeOne;

		if (NumericUtils.AreEqual(probability, TReal.One))
			return TInteger.One;

		if (NumericUtils.AreEqual(probability, TReal.One / Numbers<TReal>.Two))
			return Sample<TInteger>(random);

		return BernoulliSampler<TReal>.Sample(random, probability)
			? TInteger.One
			: TInteger.NegativeOne;
	}

	/// <summary>Fills the destination with random samples.</summary>
	public static void Fill<TInteger>(IRandom random, Span<TInteger> destination)
		where TInteger : IBinaryInteger<TInteger>, ISignedNumber<TInteger>
	{
		MathGuard.ThrowIfNull(random);

		var index = 0;

		while (index < destination.Length)
		{
			var bits = random.NextUInt64();
			var count = Math.Min(64, destination.Length - index);

			for (var i = 0; i < count; i++)
			{
				destination[index++] = (bits & 1UL) == 0
					? TInteger.NegativeOne
					: TInteger.One;

				bits >>= 1;
			}
		}
	}
}
