using MathForge.Distributions.Univariate.Discrete.Panjer;

namespace MathForge.Tests.Probability.Distributions.Univariate.Discrete.Panjer;

public sealed class PanjerDistribution_Moments_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticMeanAndVariance_WhenParametersAreValid()
    {
        var distribution = new PanjerDistribution<int, double>(0d, 2d);

        var mean = distribution.Mean;
        var variance = distribution.Variance;

        Assert.Equal(2, mean, 1e-8);
        Assert.Equal(2, variance, 1e-8);
    }
}
