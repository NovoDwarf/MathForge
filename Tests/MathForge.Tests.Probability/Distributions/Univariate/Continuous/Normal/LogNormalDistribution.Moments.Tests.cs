using MathForge.Distributions.Univariate.Continuous.Normal;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Normal;

public sealed class LogNormalDistribution_Moments_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticMeanAndVariance_WhenParametersAreValid()
    {
        var distribution = new LogNormalDistribution<double>(0d, 1d);

        var mean = distribution.Mean;
        var variance = distribution.Variance;

        Assert.Equal(Math.Exp(0.5), mean, 1e-7);
        Assert.Equal(Math.E * (Math.E - 1d), variance, 1e-7);
    }
}
