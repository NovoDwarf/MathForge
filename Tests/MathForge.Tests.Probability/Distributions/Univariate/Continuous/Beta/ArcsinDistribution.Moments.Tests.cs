using MathForge.Distributions.Univariate.Continuous.Beta;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Beta;

public sealed class ArcsinDistribution_Moments_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticMeanAndVariance_WhenParametersAreValid()
    {
        var distribution = new ArcsinDistribution<double>();

        var mean = distribution.Mean;
        var variance = distribution.Variance;

        Assert.Equal(0.5, mean, 1e-7);
        Assert.Equal(0.125, variance, 1e-7);
    }
}
