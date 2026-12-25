using MathForge.Distributions.Univariate.Continuous.Gamma;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Gamma;

public sealed class GammaDistribution_Moments_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticMeanAndVariance_WhenParametersAreValid()
    {
        var distribution = new GammaDistribution<double>(2d, 3d);

        var mean = distribution.Mean;
        var variance = distribution.Variance;

        Assert.Equal(6, mean, 1e-7);
        Assert.Equal(18, variance, 1e-7);
    }
}
