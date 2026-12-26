using MathForge.Numerics.Exceptions;
using System.Numerics;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.Binomial;

/// <summary>Generates random samples from the success count in independent trials with individual success probabilities.</summary>
public static class PoissonBinomialSampler<TReal> where TReal : IFloatingPointIeee754<TReal>
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static int Sample(IRandom random, ReadOnlySpan<TReal> probabilities)
	{
		MathGuard.ThrowIfNull(random);

		var successes = 0;

		foreach (var probability in probabilities)
		{
			if (BernoulliSampler<TReal>.Sample(random, probability))
				successes++;
		}

		return successes;
	}

	/// <summary>Draws a sample using the supplied random source.</summary>
	public static TInteger Sample<TInteger>(IRandom random, ReadOnlySpan<TReal> probabilities)
		where TInteger : IBinaryInteger<TInteger>
	{
		MathGuard.ThrowIfNull(random);

		var successes = TInteger.Zero;

		foreach (var probability in probabilities)
		{
			if (BernoulliSampler<TReal>.Sample(random, probability))
				successes = checked(successes + TInteger.One);
		}

		return successes;
	}
}
