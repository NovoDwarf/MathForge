using MathForge.Distributions.Univariate.Continuous.Uniform;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Uniform;

public sealed class IrwinHallDistribution_Moments_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticMeanAndVariance_WhenParametersAreValid()
    {
        var distribution = new IrwinHallDistribution<double>(2);

        var mean = distribution.Mean;
        var variance = distribution.Variance;

        Assert.Equal(1, mean, 1e-7);
        Assert.Equal(1d / 6d, variance, 1e-7);
    }
}
