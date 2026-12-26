using MathForge.Distributions.Univariate.Discrete.Poisson;
using MathForge.Random.Generators.SplitMix;

namespace MathForge.Tests.Probability.Distributions.Univariate.Discrete.Poisson;

public sealed class MixedPoissonDistribution_Probability_Tests
{
    [Fact]
    public void FinitePoissonMixture_MatchesConditionalMomentsAndPointMass()
    {
        var distribution = new MixedPoissonDistribution<int, double>([0, 4], [1, 1]);
        var random = new SplitMix64(42);

        var mass = distribution.ProbabilityMass(0);
        var quantile = distribution.Quantile(0.75);
        var samples = Enumerable.Range(0, 4096).Select(_ => distribution.Sample(random)).ToArray();

        Assert.Equal(0.5 * (1 + Math.Exp(-4)), mass, 12);
        Assert.Equal(2, distribution.Mean, 12);
        Assert.Equal(6, distribution.Variance, 12);
        Assert.True(distribution.CumulativeDistribution(quantile) >= 0.75);
        Assert.True(distribution.CumulativeDistribution(quantile - 1) < 0.75);
        Assert.InRange(samples.Average(), 1.8, 2.2);
    }
}
