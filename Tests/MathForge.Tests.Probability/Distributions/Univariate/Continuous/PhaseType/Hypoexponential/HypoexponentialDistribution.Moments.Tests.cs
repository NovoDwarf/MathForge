using MathForge.Distributions.Univariate.Continuous.PhaseType.Hypoexponential;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.PhaseType.Hypoexponential;

public sealed class HypoexponentialDistribution_Moments_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticMeanAndVariance_WhenParametersAreValid()
    {
        var distribution = new HypoexponentialDistribution<double>([1, 2]);

        var mean = distribution.Mean;
        var variance = distribution.Variance;

        Assert.Equal(1.5, mean, 1e-7);
        Assert.Equal(1.25, variance, 1e-7);
    }
}
