using MathForge.Distributions.Univariate.Continuous.Wigner;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Wigner;

public sealed class WignerSemicircleDistribution_Moments_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticMeanAndVariance_WhenParametersAreValid()
    {
        var distribution = new WignerSemicircleDistribution<double>(2d);

        var mean = distribution.Mean;
        var variance = distribution.Variance;

        Assert.Equal(0, mean, 1e-7);
        Assert.Equal(1, variance, 1e-7);
    }
}
