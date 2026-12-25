using MathForge.Distributions.Univariate.Discrete.Benford;

namespace MathForge.Tests.Probability.Distributions.Univariate.Discrete.Benford;

public sealed class BenfordDistribution_Probability_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticMassAndCumulativeProbability_WhenEvaluatedInsideSupport()
    {
        var distribution = new BenfordDistribution<int, double>(10);

        var mass = distribution.ProbabilityMass(1);
        var cumulative = distribution.CumulativeDistribution(1);
        var logMass = distribution.LogProbabilityMass(1);
        var logCumulative = distribution.LogCumulativeDistribution(1);

        Assert.Equal(Math.Log10(2d), mass, 1e-8);
        Assert.Equal(Math.Log10(2d), cumulative, 1e-8);
        Assert.Equal(Math.Log(Math.Log10(2d)), logMass, 1e-8);
        Assert.Equal(Math.Log(Math.Log10(2d)), logCumulative, 1e-8);
    }

    [Theory]
    [InlineData(0.1)]
    [InlineData(0.5)]
    [InlineData(0.9)]
    public void Quantile_ReturnsSmallestOutcomeReachingProbability_WhenProbabilityIsValid(double probability)
    {
        var distribution = new BenfordDistribution<int, double>(10);

        var quantile = distribution.Quantile(probability);
        var cumulative = distribution.CumulativeDistribution(quantile);
        var previousCumulative = distribution.CumulativeDistribution(quantile - 1);

        Assert.True(cumulative >= probability - 1e-10);
        Assert.True(previousCumulative < probability);
    }

    [Fact]
    public void Distribution_ReturnsZeroMassAndExpectedCumulativeProbability_WhenOutsideSupport()
    {
        var distribution = new BenfordDistribution<int, double>(10);

        var belowMass = distribution.ProbabilityMass(0);
        var belowCumulative = distribution.CumulativeDistribution(0);
        var aboveMass = distribution.ProbabilityMass(10);
        var aboveCumulative = distribution.CumulativeDistribution(10);

        Assert.Equal(0d, belowMass);
        Assert.Equal(0d, belowCumulative);
        Assert.Equal(0d, aboveMass);
        Assert.Equal(1d, aboveCumulative);
    }
}
