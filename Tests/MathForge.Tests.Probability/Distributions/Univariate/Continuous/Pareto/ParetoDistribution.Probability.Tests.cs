using MathForge.Distributions.Univariate.Continuous.Pareto;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Pareto;

public sealed class ParetoDistribution_Probability_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticDensityAndCumulativeProbability_WhenEvaluatedInsideSupport()
    {
        var distribution = new ParetoDistribution<double>(3d, 2d);

        var density = distribution.ProbabilityDensity(4d);
        var cumulative = distribution.CumulativeDistribution(4d);
        var logDensity = distribution.LogProbabilityDensity(4d);
        var logCumulative = distribution.LogCumulativeDistribution(4d);

        Assert.Equal(3d / 32d, density, 1e-7);
        Assert.Equal(0.875, cumulative, 1e-7);
        Assert.Equal(Math.Log(3d / 32d), logDensity, 1e-7);
        Assert.Equal(Math.Log(0.875), logCumulative, 1e-7);
    }

    [Theory]
    [InlineData(0.1)]
    [InlineData(0.5)]
    [InlineData(0.9)]
    public void Quantile_InvertsCumulativeDistribution_WhenProbabilityIsValid(double probability)
    {
        var distribution = new ParetoDistribution<double>(3d, 2d);

        var quantile = distribution.Quantile(probability);
        var cumulative = distribution.CumulativeDistribution(quantile);

        Assert.Equal(probability, cumulative, 1e-7);
    }

    [Fact]
    public void Distribution_ReturnsZeroDensityAndExpectedCumulativeProbability_WhenOutsideSupport()
    {
        var distribution = new ParetoDistribution<double>(3d, 2d);

        var belowDensity = distribution.ProbabilityDensity(1d);
        var belowCumulative = distribution.CumulativeDistribution(1d);

        Assert.Equal(0d, belowDensity);
        Assert.Equal(0d, belowCumulative);
    }
}
