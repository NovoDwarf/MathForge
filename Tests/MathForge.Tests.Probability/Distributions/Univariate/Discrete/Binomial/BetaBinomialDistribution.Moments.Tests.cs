using MathForge.Distributions.Univariate.Discrete.Binomial;

namespace MathForge.Tests.Probability.Distributions.Univariate.Discrete.Binomial;

public sealed class BetaBinomialDistribution_Moments_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticMeanAndVariance_WhenParametersAreValid()
    {
        var distribution = new BetaBinomialDistribution<int, double>(3, 1d, 1d);

        var mean = distribution.Mean;
        var variance = distribution.Variance;

        Assert.Equal(1.5, mean, 1e-8);
        Assert.Equal(1.25, variance, 1e-8);
    }
}
