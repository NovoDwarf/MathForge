using MathForge.Distributions.Univariate.Continuous.Uniform;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Uniform;

public sealed class UniformDistribution_Moments_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticMeanAndVariance_WhenParametersAreValid()
    {
        var distribution = new UniformDistribution<double>(2d, 6d);

        var mean = distribution.Mean;
        var variance = distribution.Variance;

        Assert.Equal(4, mean, 1e-7);
        Assert.Equal(4d / 3d, variance, 1e-7);
    }
}
