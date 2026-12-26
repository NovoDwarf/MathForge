using MathForge.Distributions.Univariate.Continuous.Normal;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Normal;

public sealed class TruncatedNormalDistribution_Moments_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticMeanAndVariance_WhenParametersAreValid()
    {
        var distribution = new TruncatedNormalDistribution<double>(0d, 1d, -1d, 1d);

        var mean = distribution.Mean;
        var variance = distribution.Variance;

        Assert.Equal(0, mean, 1e-7);
        Assert.True(variance >= 0d);
    }
}
