using MathForge.Distributions.Univariate.Continuous.Normal;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Normal;

public sealed class TruncatedNormalDistribution_Probability_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticDensityAndCumulativeProbability_WhenEvaluatedInsideSupport()
    {
        var distribution = new TruncatedNormalDistribution<double>(0d, 1d, -1d, 1d);

        var density = distribution.ProbabilityDensity(0d);
        var cumulative = distribution.CumulativeDistribution(0d);
        var logDensity = distribution.LogProbabilityDensity(0d);
        var logCumulative = distribution.LogCumulativeDistribution(0d);

        Assert.Equal(1d / (Math.Sqrt(2d * Math.PI) * 0.6826894921370859), density, 1e-7);
        Assert.Equal(0.5, cumulative, 1e-7);
        Assert.Equal(Math.Log(1d / (Math.Sqrt(2d * Math.PI) * 0.6826894921370859)), logDensity, 1e-7);
        Assert.Equal(Math.Log(0.5), logCumulative, 1e-7);
    }

    [Theory]
    [InlineData(0.1)]
    [InlineData(0.5)]
    [InlineData(0.9)]
    public void Quantile_InvertsCumulativeDistribution_WhenProbabilityIsValid(double probability)
    {
        var distribution = new TruncatedNormalDistribution<double>(0d, 1d, -1d, 1d);

        var quantile = distribution.Quantile(probability);
        var cumulative = distribution.CumulativeDistribution(quantile);

        Assert.Equal(probability, cumulative, 1e-7);
    }

    [Fact]
    public void Distribution_ReturnsZeroDensityAndExpectedCumulativeProbability_WhenOutsideSupport()
    {
        var distribution = new TruncatedNormalDistribution<double>(0d, 1d, -1d, 1d);

        var belowDensity = distribution.ProbabilityDensity(-2d);
        var belowCumulative = distribution.CumulativeDistribution(-2d);
        var aboveDensity = distribution.ProbabilityDensity(2d);
        var aboveCumulative = distribution.CumulativeDistribution(2d);

        Assert.Equal(0d, belowDensity);
        Assert.Equal(0d, belowCumulative);
        Assert.Equal(0d, aboveDensity);
        Assert.Equal(1d, aboveCumulative);
    }
}
