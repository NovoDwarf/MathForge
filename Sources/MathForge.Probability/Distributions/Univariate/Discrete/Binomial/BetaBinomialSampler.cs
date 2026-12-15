using MathForge.Distributions.Univariate.Continuous.Beta;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.Binomial;

/// <summary>Generates random samples from the number of successes in binomial trials with a beta-distributed success probability.</summary>
internal static class BetaBinomialSampler
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static int Sample(IRandom random, int trials, double alpha, double beta)
	{
		ArgumentNullException.ThrowIfNull(random);

		if (trials == 0)
			return 0;

		var probability = BetaSampler.Sample(random, alpha, beta);

		return BinomialSampler.Sample(random, trials, probability);
	}
}
