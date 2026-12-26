using MathForge.Distributions.Univariate.Discrete.Hypergeometric;

namespace MathForge.Tests.Probability.Distributions.Univariate.Discrete.Hypergeometric;

public sealed class HypergeometricDistribution_Moments_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticMeanAndVariance_WhenParametersAreValid()
    {
        var distribution = new HypergeometricDistribution<int, double>(4, 2, 2);

        var mean = distribution.Mean;
        var variance = distribution.Variance;

        Assert.Equal(1, mean, 1e-8);
        Assert.Equal(1d / 3d, variance, 1e-8);
    }
}
