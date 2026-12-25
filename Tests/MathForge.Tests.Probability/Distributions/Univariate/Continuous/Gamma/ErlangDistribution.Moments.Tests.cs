using MathForge.Distributions.Univariate.Continuous.Gamma;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Gamma;

public sealed class ErlangDistribution_Moments_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticMeanAndVariance_WhenParametersAreValid()
    {
        var distribution = new ErlangDistribution<double>(2, 2d);

        var mean = distribution.Mean;
        var variance = distribution.Variance;

        Assert.Equal(1, mean, 1e-7);
        Assert.Equal(0.5, variance, 1e-7);
    }
}
