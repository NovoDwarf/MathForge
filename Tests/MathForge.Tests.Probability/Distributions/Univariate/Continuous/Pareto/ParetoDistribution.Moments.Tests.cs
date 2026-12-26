using MathForge.Distributions.Univariate.Continuous.Pareto;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Pareto;

public sealed class ParetoDistribution_Moments_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticMeanAndVariance_WhenParametersAreValid()
    {
        var distribution = new ParetoDistribution<double>(3d, 2d);

        var mean = distribution.Mean;
        var variance = distribution.Variance;

        Assert.Equal(3, mean, 1e-7);
        Assert.Equal(3, variance, 1e-7);
    }
}
