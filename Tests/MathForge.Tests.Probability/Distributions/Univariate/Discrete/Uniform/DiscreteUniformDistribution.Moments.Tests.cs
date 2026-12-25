using MathForge.Distributions.Univariate.Discrete.Uniform;

namespace MathForge.Tests.Probability.Distributions.Univariate.Discrete.Uniform;

public sealed class DiscreteUniformDistribution_Moments_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticMeanAndVariance_WhenParametersAreValid()
    {
        var distribution = new DiscreteUniformDistribution<int, double>(2, 5);

        var mean = distribution.Mean;
        var variance = distribution.Variance;

        Assert.Equal(3.5, mean, 1e-8);
        Assert.Equal(1.25, variance, 1e-8);
    }
}
