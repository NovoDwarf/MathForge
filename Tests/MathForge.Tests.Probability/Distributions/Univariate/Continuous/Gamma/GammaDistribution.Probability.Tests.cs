using MathForge.Distributions.Univariate.Continuous.Gamma;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Gamma;

public sealed class GammaDistribution_Probability_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticDensityAndCumulativeProbability_WhenEvaluatedInsideSupport()
    {
        var distribution = new GammaDistribution<double>(2d, 3d);

        var density = distribution.ProbabilityDensity(3d);
        var cumulative = distribution.CumulativeDistribution(3d);
        var logDensity = distribution.LogProbabilityDensity(3d);
        var logCumulative = distribution.LogCumulativeDistribution(3d);

        Assert.Equal(Math.Exp(-1d) / 3d, density, 1e-7);
        Assert.Equal(1d - 2d / Math.E, cumulative, 1e-7);
        Assert.Equal(Math.Log(Math.Exp(-1d) / 3d), logDensity, 1e-7);
        Assert.Equal(Math.Log(1d - 2d / Math.E), logCumulative, 1e-7);
    }

    [Theory]
    [InlineData(0.1)]
    [InlineData(0.5)]
    [InlineData(0.9)]
    public void Quantile_InvertsCumulativeDistribution_WhenProbabilityIsValid(double probability)
    {
        var distribution = new GammaDistribution<double>(2d, 3d);

        var quantile = distribution.Quantile(probability);
        var cumulative = distribution.CumulativeDistribution(quantile);

        Assert.Equal(probability, cumulative, 1e-7);
    }

    [Fact]
    public void Distribution_ReturnsZeroDensityAndExpectedCumulativeProbability_WhenOutsideSupport()
    {
        var distribution = new GammaDistribution<double>(2d, 3d);

        var belowDensity = distribution.ProbabilityDensity(-1d);
        var belowCumulative = distribution.CumulativeDistribution(-1d);

        Assert.Equal(0d, belowDensity);
        Assert.Equal(0d, belowCumulative);
    }
}
