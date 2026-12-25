using MathForge.Distributions.Univariate.Discrete.Geometric;

namespace MathForge.Tests.Probability.Distributions.Univariate.Discrete.Geometric;

public sealed class GeometricDistribution_Moments_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticMeanAndVariance_WhenParametersAreValid()
    {
        var distribution = new GeometricDistribution<int, double>(0.5);

        var mean = distribution.Mean;
        var variance = distribution.Variance;

        Assert.Equal(2, mean, 1e-8);
        Assert.Equal(2, variance, 1e-8);
    }
}
