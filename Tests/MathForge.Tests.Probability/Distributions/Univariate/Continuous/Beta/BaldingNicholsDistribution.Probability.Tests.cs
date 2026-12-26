using MathForge.Distributions.Univariate.Continuous.Beta;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Beta;

public sealed class BaldingNicholsDistribution_Probability_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticDensityAndCumulativeProbability_WhenEvaluatedInsideSupport()
    {
        var distribution = new BaldingNicholsDistribution<double>(0.5, 0.2);

        var density = distribution.ProbabilityDensity(0.5d);
        var cumulative = distribution.CumulativeDistribution(0.5d);
        var logDensity = distribution.LogProbabilityDensity(0.5d);
        var logCumulative = distribution.LogCumulativeDistribution(0.5d);

        Assert.Equal(1.5, density, 1e-7);
        Assert.Equal(0.5, cumulative, 1e-7);
        Assert.Equal(Math.Log(1.5), logDensity, 1e-7);
        Assert.Equal(Math.Log(0.5), logCumulative, 1e-7);
    }

    [Theory]
    [InlineData(0.1)]
    [InlineData(0.5)]
    [InlineData(0.9)]
    public void Quantile_InvertsCumulativeDistribution_WhenProbabilityIsValid(double probability)
    {
        var distribution = new BaldingNicholsDistribution<double>(0.5, 0.2);

        var quantile = distribution.Quantile(probability);
        var cumulative = distribution.CumulativeDistribution(quantile);

        Assert.Equal(probability, cumulative, 1e-7);
    }

    [Fact]
    public void Distribution_ReturnsZeroDensityAndExpectedCumulativeProbability_WhenOutsideSupport()
    {
        var distribution = new BaldingNicholsDistribution<double>(0.5, 0.2);

        var belowDensity = distribution.ProbabilityDensity(-1d);
        var belowCumulative = distribution.CumulativeDistribution(-1d);
        var aboveDensity = distribution.ProbabilityDensity(2d);
        var aboveCumulative = distribution.CumulativeDistribution(2d);

        Assert.Equal(0d, belowDensity);
        Assert.Equal(0d, belowCumulative);
        Assert.Equal(0d, aboveDensity);
        Assert.Equal(1d, aboveCumulative);
    }
}
