using MathForge.Distributions.Univariate.Discrete.Hypergeometric;

namespace MathForge.Tests.Probability.Distributions.Univariate.Discrete.Hypergeometric;

public sealed class NegativeHypergeometricDistribution_Moments_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticMeanAndVariance_WhenParametersAreValid()
    {
        var distribution = new NegativeHypergeometricDistribution<int, double>(2, 2, 1);

        var mean = distribution.Mean;
        var variance = distribution.Variance;

        Assert.Equal(2d / 3d, mean, 1e-8);
        Assert.Equal(5d / 9d, variance, 1e-8);
    }
}
