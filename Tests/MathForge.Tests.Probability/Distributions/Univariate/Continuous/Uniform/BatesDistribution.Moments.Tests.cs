using MathForge.Distributions.Univariate.Continuous.Uniform;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Uniform;

public sealed class BatesDistribution_Moments_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticMeanAndVariance_WhenParametersAreValid()
    {
        var distribution = new BatesDistribution<double>(2);

        var mean = distribution.Mean;
        var variance = distribution.Variance;

        Assert.Equal(0.5, mean, 1e-7);
        Assert.Equal(1d / 24d, variance, 1e-7);
    }
}
