using MathForge.Numerics.Exceptions;
using System.Numerics;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.Binomial;

/// <summary>Generates random samples from the grouped poisson binomial distribution.</summary>
public static class GroupedPoissonBinomialSampler<TReal> where TReal : IFloatingPointIeee754<TReal>
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static int Sample(IRandom random, ReadOnlySpan<BernoulliGroup<TReal>> groups)
	{
		MathGuard.ThrowIfNull(random);

		var result = 0;

		foreach (var group in groups)
			result = checked(result + BinomialSampler<TReal>.Sample(random, group.Count, group.Probability));

		return result;
	}

	/// <summary>Groups trials with equal success probabilities.</summary>
	public static BernoulliGroup<TReal>[] CreateGroups(IEnumerable<TReal> probabilities)
	{
		MathGuard.ThrowIfNull(probabilities);
		return [.. probabilities.GroupBy(p => p).Select(group => new BernoulliGroup<TReal>(group.Count(), group.Key))];
	}
}
