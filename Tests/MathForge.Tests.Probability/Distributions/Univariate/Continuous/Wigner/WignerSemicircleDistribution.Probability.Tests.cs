using MathForge.Distributions.Univariate.Continuous.Wigner;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Wigner;

public sealed class WignerSemicircleDistribution_Probability_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticDensityAndCumulativeProbability_WhenEvaluatedInsideSupport()
    {
        var distribution = new WignerSemicircleDistribution<double>(2d);

        var density = distribution.ProbabilityDensity(0d);
        var cumulative = distribution.CumulativeDistribution(0d);
        var logDensity = distribution.LogProbabilityDensity(0d);
        var logCumulative = distribution.LogCumulativeDistribution(0d);

        Assert.Equal(1d / Math.PI, density, 1e-7);
        Assert.Equal(0.5, cumulative, 1e-7);
        Assert.Equal(Math.Log(1d / Math.PI), logDensity, 1e-7);
        Assert.Equal(Math.Log(0.5), logCumulative, 1e-7);
    }

    [Theory]
    [InlineData(0.1)]
    [InlineData(0.5)]
    [InlineData(0.9)]
    public void Quantile_InvertsCumulativeDistribution_WhenProbabilityIsValid(double probability)
    {
        var distribution = new WignerSemicircleDistribution<double>(2d);

        var quantile = distribution.Quantile(probability);
        var cumulative = distribution.CumulativeDistribution(quantile);

        Assert.Equal(probability, cumulative, 1e-7);
    }

    [Fact]
    public void Distribution_ReturnsZeroDensityAndExpectedCumulativeProbability_WhenOutsideSupport()
    {
        var distribution = new WignerSemicircleDistribution<double>(2d);

        var belowDensity = distribution.ProbabilityDensity(-3d);
        var belowCumulative = distribution.CumulativeDistribution(-3d);
        var aboveDensity = distribution.ProbabilityDensity(3d);
        var aboveCumulative = distribution.CumulativeDistribution(3d);

        Assert.Equal(0d, belowDensity);
        Assert.Equal(0d, belowCumulative);
        Assert.Equal(0d, aboveDensity);
        Assert.Equal(1d, aboveCumulative);
    }
}
