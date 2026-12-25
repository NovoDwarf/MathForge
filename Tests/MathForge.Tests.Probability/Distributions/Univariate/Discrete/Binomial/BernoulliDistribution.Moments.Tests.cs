using MathForge.Distributions.Univariate.Discrete.Binomial;

namespace MathForge.Tests.Probability.Distributions.Univariate.Discrete.Binomial;

public sealed class BernoulliDistribution_Moments_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticMeanAndVariance_WhenParametersAreValid()
    {
        var distribution = new BernoulliDistribution<int, double>(0.25);

        var mean = distribution.Mean;
        var variance = distribution.Variance;

        Assert.Equal(0.25, mean, 1e-8);
        Assert.Equal(0.1875, variance, 1e-8);
    }
}
