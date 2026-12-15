using System.Numerics;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.Binomial;

/// <summary>Generates random samples from the success count in independent trials with individual success probabilities.</summary>
public static class PoissonBinomialSampler
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static int Sample(IRandom random, ReadOnlySpan<double> probabilities)
	{
		ArgumentNullException.ThrowIfNull(random);

		var successes = 0;

		foreach (var probability in probabilities)
		{
			if (BernoulliSampler.Sample(random, probability))
				successes++;
		}

		return successes;
	}

	/// <summary>Draws a sample using the supplied random source.</summary>
	public static TInteger Sample<TInteger, TReal>(IRandom random, ReadOnlySpan<TReal> probabilities)
		where TInteger : IBinaryInteger<TInteger>
		where TReal : IFloatingPointIeee754<TReal>
	{
		ArgumentNullException.ThrowIfNull(random);

		var successes = TInteger.Zero;

		foreach (var probability in probabilities)
		{
			if (BernoulliSampler.Sample(random, probability))
				successes = checked(successes + TInteger.One);
		}

		return successes;
	}
}
