using MathForge.Distributions.Univariate.Continuous.Triangular;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Triangular;

public sealed class TriangularDistribution_Moments_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticMeanAndVariance_WhenParametersAreValid()
    {
        var distribution = new TriangularDistribution<double>(0d, 4d, 2d);

        var mean = distribution.Mean;
        var variance = distribution.Variance;

        Assert.Equal(2, mean, 1e-7);
        Assert.Equal(2d / 3d, variance, 1e-7);
    }
}
