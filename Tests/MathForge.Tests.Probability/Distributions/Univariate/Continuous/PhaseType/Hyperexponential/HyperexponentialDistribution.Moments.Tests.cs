using MathForge.Distributions.Univariate.Continuous.PhaseType.Hyperexponential;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.PhaseType.Hyperexponential;

public sealed class HyperexponentialDistribution_Moments_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticMeanAndVariance_WhenParametersAreValid()
    {
        var distribution = new HyperexponentialDistribution<double>([0.25, 0.75], [1, 2]);

        var mean = distribution.Mean;
        var variance = distribution.Variance;

        Assert.Equal(0.625, mean, 1e-7);
        Assert.Equal(0.484375, variance, 1e-7);
    }
}
