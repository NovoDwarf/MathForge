using MathForge.Distributions.Univariate.Continuous.PhaseType.Hyperexponential;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.PhaseType.Hyperexponential;

public sealed class HyperexponentialDistribution_Probability_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticDensityAndCumulativeProbability_WhenEvaluatedInsideSupport()
    {
        var distribution = new HyperexponentialDistribution<double>([0.25, 0.75], [1, 2]);

        var density = distribution.ProbabilityDensity(1d);
        var cumulative = distribution.CumulativeDistribution(1d);
        var logDensity = distribution.LogProbabilityDensity(1d);
        var logCumulative = distribution.LogCumulativeDistribution(1d);

        Assert.Equal(0.25 / Math.E + 1.5 * Math.Exp(-2), density, 1e-7);
        Assert.Equal(1d - 0.25 / Math.E - 0.75 * Math.Exp(-2), cumulative, 1e-7);
        Assert.Equal(Math.Log(0.25 / Math.E + 1.5 * Math.Exp(-2)), logDensity, 1e-7);
        Assert.Equal(Math.Log(1d - 0.25 / Math.E - 0.75 * Math.Exp(-2)), logCumulative, 1e-7);
    }

    [Theory]
    [InlineData(0.1)]
    [InlineData(0.5)]
    [InlineData(0.9)]
    public void Quantile_InvertsCumulativeDistribution_WhenProbabilityIsValid(double probability)
    {
        var distribution = new HyperexponentialDistribution<double>([0.25, 0.75], [1, 2]);

        var quantile = distribution.Quantile(probability);
        var cumulative = distribution.CumulativeDistribution(quantile);

        Assert.Equal(probability, cumulative, 1e-7);
    }

    [Fact]
    public void Distribution_ReturnsZeroDensityAndExpectedCumulativeProbability_WhenOutsideSupport()
    {
        var distribution = new HyperexponentialDistribution<double>([0.25, 0.75], [1, 2]);

        var belowDensity = distribution.ProbabilityDensity(-1d);
        var belowCumulative = distribution.CumulativeDistribution(-1d);

        Assert.Equal(0d, belowDensity);
        Assert.Equal(0d, belowCumulative);
    }
}
