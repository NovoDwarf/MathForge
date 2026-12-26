using MathForge.Distributions.Univariate.Continuous.Uniform;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Uniform;

public sealed class UniformDistribution_Probability_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticDensityAndCumulativeProbability_WhenEvaluatedInsideSupport()
    {
        var distribution = new UniformDistribution<double>(2d, 6d);

        var density = distribution.ProbabilityDensity(3d);
        var cumulative = distribution.CumulativeDistribution(3d);
        var logDensity = distribution.LogProbabilityDensity(3d);
        var logCumulative = distribution.LogCumulativeDistribution(3d);

        Assert.Equal(0.25, density, 1e-7);
        Assert.Equal(0.25, cumulative, 1e-7);
        Assert.Equal(Math.Log(0.25), logDensity, 1e-7);
        Assert.Equal(Math.Log(0.25), logCumulative, 1e-7);
    }

    [Theory]
    [InlineData(0.1)]
    [InlineData(0.5)]
    [InlineData(0.9)]
    public void Quantile_InvertsCumulativeDistribution_WhenProbabilityIsValid(double probability)
    {
        var distribution = new UniformDistribution<double>(2d, 6d);

        var quantile = distribution.Quantile(probability);
        var cumulative = distribution.CumulativeDistribution(quantile);

        Assert.Equal(probability, cumulative, 1e-7);
    }

    [Fact]
    public void Distribution_ReturnsZeroDensityAndExpectedCumulativeProbability_WhenOutsideSupport()
    {
        var distribution = new UniformDistribution<double>(2d, 6d);

        var belowDensity = distribution.ProbabilityDensity(1d);
        var belowCumulative = distribution.CumulativeDistribution(1d);
        var aboveDensity = distribution.ProbabilityDensity(7d);
        var aboveCumulative = distribution.CumulativeDistribution(7d);

        Assert.Equal(0d, belowDensity);
        Assert.Equal(0d, belowCumulative);
        Assert.Equal(0d, aboveDensity);
        Assert.Equal(1d, aboveCumulative);
    }
}
