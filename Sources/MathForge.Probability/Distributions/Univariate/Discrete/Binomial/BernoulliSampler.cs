using MathForge.Numerics.Exceptions;
using System.Numerics;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.Binomial;

/// <summary>Generates random samples from the outcome of one trial encoded as zero or one.</summary>
public static class BernoulliSampler
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static TInteger Sample<TInteger, TReal>(IRandom random, TReal probability)
		where TInteger : IBinaryInteger<TInteger>
		where TReal : IFloatingPointIeee754<TReal>
		=> Sample(random, probability) ? TInteger.One : TInteger.Zero;

	/// <summary>Draws a sample using the supplied random source.</summary>
	public static bool Sample<TReal>(IRandom random, TReal probability) where TReal : IFloatingPointIeee754<TReal>
	{
		ArgumentNullException.ThrowIfNull(random);
		MathArgumentException.ThrowIfNotProbability(probability);

		if (probability == TReal.Zero)
			return false;

		if (probability == TReal.One)
			return true;

		return random.NextDouble() < double.CreateChecked(probability);
	}
}
