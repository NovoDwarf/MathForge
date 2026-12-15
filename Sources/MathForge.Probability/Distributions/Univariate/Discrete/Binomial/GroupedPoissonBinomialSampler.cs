using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.Binomial;

/// <summary>Generates random samples from the grouped poisson binomial distribution.</summary>
public static class GroupedPoissonBinomialSampler
{
	/// <summary>Draws a sample using the supplied random source.</summary>
	public static int Sample(IRandom random, ReadOnlySpan<BernoulliGroup> groups)
	{
		ArgumentNullException.ThrowIfNull(random);

		var result = 0;

		foreach (var group in groups)
			result = checked(result + BinomialSampler.Sample(random, group.Count, group.Probability));

		return result;
	}

	/// <summary>Groups trials with equal success probabilities.</summary>
	public static BernoulliGroup[] CreateGroups(IEnumerable<double> probabilities)
	{
		ArgumentNullException.ThrowIfNull(probabilities);

		return
		[
			.. probabilities.GroupBy(p => p).Select(group => new BernoulliGroup(group.Count(), group.Key))
		];
	}
}
