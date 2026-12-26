using MathForge.Distributions.Univariate.Discrete.Poisson;

namespace MathForge.Tests.Probability.Distributions.Univariate.Discrete.Poisson;

public sealed class PoissonDistribution_Moments_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticMeanAndVariance_WhenParametersAreValid()
    {
        var distribution = new PoissonDistribution<int, double>(2d);

        var mean = distribution.Mean;
        var variance = distribution.Variance;

        Assert.Equal(2, mean, 1e-8);
        Assert.Equal(2, variance, 1e-8);
    }
}
