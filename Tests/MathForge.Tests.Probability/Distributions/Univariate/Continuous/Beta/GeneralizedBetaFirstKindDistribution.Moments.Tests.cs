using MathForge.Distributions.Univariate.Continuous.Beta;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Beta;

public sealed class GeneralizedBetaFirstKindDistribution_Moments_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticMeanAndVariance_WhenParametersAreValid()
    {
        var distribution = new GeneralizedBetaFirstKindDistribution<double>(1d, 1d, 1d, 2d);

        var mean = distribution.Mean;
        var variance = distribution.Variance;

        Assert.Equal(1, mean, 1e-7);
        Assert.Equal(1d / 3d, variance, 1e-7);
    }
}
