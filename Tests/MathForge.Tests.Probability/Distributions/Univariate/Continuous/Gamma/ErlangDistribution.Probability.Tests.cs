using MathForge.Distributions.Univariate.Continuous.Gamma;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Gamma;

public sealed class ErlangDistribution_Probability_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticDensityAndCumulativeProbability_WhenEvaluatedInsideSupport()
    {
        var distribution = new ErlangDistribution<double>(2, 2d);

        var density = distribution.ProbabilityDensity(0.5d);
        var cumulative = distribution.CumulativeDistribution(0.5d);
        var logDensity = distribution.LogProbabilityDensity(0.5d);
        var logCumulative = distribution.LogCumulativeDistribution(0.5d);

        Assert.Equal(2d / Math.E, density, 1e-7);
        Assert.Equal(1d - 2d / Math.E, cumulative, 1e-7);
        Assert.Equal(Math.Log(2d / Math.E), logDensity, 1e-7);
        Assert.Equal(Math.Log(1d - 2d / Math.E), logCumulative, 1e-7);
    }

    [Theory]
    [InlineData(0.1)]
    [InlineData(0.5)]
    [InlineData(0.9)]
    public void Quantile_InvertsCumulativeDistribution_WhenProbabilityIsValid(double probability)
    {
        var distribution = new ErlangDistribution<double>(2, 2d);

        var quantile = distribution.Quantile(probability);
        var cumulative = distribution.CumulativeDistribution(quantile);

        Assert.Equal(probability, cumulative, 1e-7);
    }

    [Fact]
    public void Distribution_ReturnsZeroDensityAndExpectedCumulativeProbability_WhenOutsideSupport()
    {
        var distribution = new ErlangDistribution<double>(2, 2d);

        var belowDensity = distribution.ProbabilityDensity(-1d);
        var belowCumulative = distribution.CumulativeDistribution(-1d);

        Assert.Equal(0d, belowDensity);
        Assert.Equal(0d, belowCumulative);
    }
}
