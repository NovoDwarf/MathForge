using MathForge.Distributions.Univariate.Continuous.Weibull;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Weibull;

public sealed class WeibullDistribution_Moments_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticMeanAndVariance_WhenParametersAreValid()
    {
        var distribution = new WeibullDistribution<double>(2d, 3d);

        var mean = distribution.Mean;
        var variance = distribution.Variance;

        Assert.Equal(3d * Math.Sqrt(Math.PI) / 2d, mean, 1e-7);
        Assert.Equal(9d * (1d - Math.PI / 4d), variance, 1e-7);
    }
}
