using MathForge.Distributions.Univariate.Continuous.Normal;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Normal;

public sealed class NormalDistribution_Moments_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticMeanAndVariance_WhenParametersAreValid()
    {
        var distribution = new NormalDistribution<double>(2d, 3d);

        var mean = distribution.Mean;
        var variance = distribution.Variance;

        Assert.Equal(2, mean, 1e-7);
        Assert.Equal(9, variance, 1e-7);
    }
}
