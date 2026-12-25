using MathForge.Distributions.Univariate.Discrete.Binomial;

namespace MathForge.Tests.Probability.Distributions.Univariate.Discrete.Binomial;

public sealed class PoissonBinomialDistribution_Moments_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticMeanAndVariance_WhenParametersAreValid()
    {
        var distribution = new PoissonBinomialDistribution<int, double>([0.25, 0.5]);

        var mean = distribution.Mean;
        var variance = distribution.Variance;

        Assert.Equal(0.75, mean, 1e-8);
        Assert.Equal(0.4375, variance, 1e-8);
    }
}
