using MathForge.Distributions.Multivariate.Discrete;
using MathForge.Random.Generators.SplitMix;

namespace MathForge.Tests.Probability.Distributions.Multivariate.Discrete;

public sealed class MultinomialDistribution_Probability_Tests
{
    [Fact]
    public void Counts_MatchMultinomialMassAndRemainOnSupport()
    {
        var distribution = new MultinomialDistribution<double>(3, [1, 2, 1, 0]);
        var random = new SplitMix64(42);

        var mass = distribution.ProbabilityMass([1, 1, 1, 0]);
        var samples = Enumerable.Range(0, 2048).Select(_ => distribution.Sample(random)).ToArray();

        Assert.Equal(6 * 0.25 * 0.5 * 0.25, mass, 12);
        Assert.Equal(0, distribution.ProbabilityMass([0, 0, 0, 3]));
        Assert.All(samples, counts => { Assert.Equal(3, counts.Sum()); Assert.Equal(0, counts[3]); });
        Assert.InRange(samples.Average(counts => counts[1]), 1.4, 1.6);
    }
}
