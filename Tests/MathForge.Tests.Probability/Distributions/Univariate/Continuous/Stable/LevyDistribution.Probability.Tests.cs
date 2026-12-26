using MathForge.Distributions.Univariate.Continuous.Stable;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Stable;

public sealed class LevyDistribution_Probability_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticDensityAndCumulativeProbability_WhenEvaluatedInsideSupport()
    {
        var distribution = new LevyDistribution<double>(0d, 1d);

        var density = distribution.ProbabilityDensity(1d);
        var cumulative = distribution.CumulativeDistribution(1d);
        var logDensity = distribution.LogProbabilityDensity(1d);
        var logCumulative = distribution.LogCumulativeDistribution(1d);

        Assert.Equal(Math.Exp(-0.5) / Math.Sqrt(2d * Math.PI), density, 1e-7);
        Assert.Equal(0.31731050786291415, cumulative, 1e-7);
        Assert.Equal(Math.Log(Math.Exp(-0.5) / Math.Sqrt(2d * Math.PI)), logDensity, 1e-7);
        Assert.Equal(Math.Log(0.31731050786291415), logCumulative, 1e-7);
    }

    [Theory]
    [InlineData(0.1)]
    [InlineData(0.5)]
    [InlineData(0.9)]
    public void Quantile_InvertsCumulativeDistribution_WhenProbabilityIsValid(double probability)
    {
        var distribution = new LevyDistribution<double>(0d, 1d);

        var quantile = distribution.Quantile(probability);
        var cumulative = distribution.CumulativeDistribution(quantile);

        Assert.Equal(probability, cumulative, 1e-7);
    }

    [Fact]
    public void Distribution_ReturnsZeroDensityAndExpectedCumulativeProbability_WhenOutsideSupport()
    {
        var distribution = new LevyDistribution<double>(0d, 1d);

        var belowDensity = distribution.ProbabilityDensity(-1d);
        var belowCumulative = distribution.CumulativeDistribution(-1d);

        Assert.Equal(0d, belowDensity);
        Assert.Equal(0d, belowCumulative);
    }
}
