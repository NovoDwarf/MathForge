using MathForge.Distributions.Multivariate.Continuous;
using MathForge.Random.Generators.SplitMix;

namespace MathForge.Tests.Probability.Distributions.Multivariate.Continuous;

public sealed class DirichletDistribution_Probability_Tests
{
    [Fact]
    public void Distribution_MatchesUniformSimplexAndDefensiveParameters()
    {
        double[] concentrations = [1, 1, 1];
        var distribution = new DirichletDistribution<double>(concentrations);
        concentrations[0] = 100;

        var density = distribution.ProbabilityDensity([0.2, 0.3, 0.5]);
        var covariance = distribution.Covariance;
        var sample = distribution.Sample(new SplitMix64(42));

        Assert.Equal(2, density, 10);
        Assert.Equal(1d / 18, covariance[0, 0], 12);
        Assert.Equal(-1d / 36, covariance[0, 1], 12);
        Assert.Equal(1, sample.Sum(), 12);
        Assert.All(sample, x => Assert.InRange(x, 0, 1));
        Assert.Equal(0, distribution.ProbabilityDensity([0.2, 0.1, 0.5]));
    }
}
