using MathForge.Distributions.Univariate.Mixed;

namespace MathForge.Tests.Probability.Distributions.Univariate.Mixed;

public sealed class RectifiedGaussianDistribution_Moments_Tests
{
    [Fact]
    public void StandardLaw_MatchesAnalyticMixedMoments()
    {
        var distribution = new RectifiedGaussianDistribution<double>();

        var mean = distribution.Mean;
        var variance = distribution.Variance;

        Assert.Equal(1 / Math.Sqrt(Math.Tau), mean, 10);
        Assert.Equal(0.5 - 1 / Math.Tau, variance, 10);
        Assert.Equal(Math.Log(0.5), distribution.LogProbabilityMass(0), 12);
        Assert.Equal(double.NegativeInfinity, distribution.LogProbabilityMass(1));
    }
}
