using MathForge.Distributions.Univariate.Discrete.Categorical;

namespace MathForge.Tests.Probability.Distributions.Univariate.Discrete.Categorical;

public sealed class CategoricalDistribution_Moments_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticMeanAndVariance_WhenParametersAreValid()
    {
        var distribution = new CategoricalDistribution<int, double>([1, 2, 1]);

        var mean = distribution.Mean;
        var variance = distribution.Variance;

        Assert.Equal(1, mean, 1e-8);
        Assert.Equal(0.5, variance, 1e-8);
    }
}
