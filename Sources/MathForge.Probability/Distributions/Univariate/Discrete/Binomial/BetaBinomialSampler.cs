using MathForge.Numerics.Exceptions;
using System.Numerics;
using MathForge.Distributions.Univariate.Continuous.Beta;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.Binomial;

/// <summary>Generates random samples from the number of successes in binomial trials with a beta-distributed success probability.</summary>
internal static class BetaBinomialSampler<TReal> where TReal : IFloatingPointIeee754<TReal>
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static int Sample(IRandom random, int trials, TReal alpha, TReal beta)
	{
		MathGuard.ThrowIfNull(random);

		if (trials == 0)
			return 0;

		var probability = BetaSampler<TReal>.Sample(random, alpha, beta);
		return BinomialSampler<TReal>.Sample(random, trials, probability);
	}
}
