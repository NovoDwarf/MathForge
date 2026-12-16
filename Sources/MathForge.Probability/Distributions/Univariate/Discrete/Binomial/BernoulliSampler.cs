using System.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.Binomial;

/// <summary>Generates random samples from the outcome of one trial encoded as zero or one.</summary>
public static class BernoulliSampler<TReal>
	where TReal : IFloatingPointIeee754<TReal>
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static TInteger Sample<TInteger>(IRandom random, TReal probability)
		where TInteger : IBinaryInteger<TInteger>

		=> Sample(random, probability) ? TInteger.One : TInteger.Zero;

	/// <summary>Draws a sample using the supplied random source.</summary>
	public static bool Sample(IRandom random, TReal probability)
	{
		ArgumentNullException.ThrowIfNull(random);
		MathArgumentException.ThrowIfNotProbability(probability);

		if (probability == TReal.Zero)
			return false;

		if (probability == TReal.One)
			return true;

		return random.NextFloatingPoint<TReal>() < probability;
	}
}
