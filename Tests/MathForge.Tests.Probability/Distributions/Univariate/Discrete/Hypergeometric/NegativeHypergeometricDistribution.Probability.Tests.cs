using MathForge.Distributions.Univariate.Discrete.Hypergeometric;

namespace MathForge.Tests.Probability.Distributions.Univariate.Discrete.Hypergeometric;

public sealed class NegativeHypergeometricDistribution_Probability_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticMassAndCumulativeProbability_WhenEvaluatedInsideSupport()
    {
        var distribution = new NegativeHypergeometricDistribution<int, double>(2, 2, 1);

        var mass = distribution.ProbabilityMass(1);
        var cumulative = distribution.CumulativeDistribution(1);
        var logMass = distribution.LogProbabilityMass(1);
        var logCumulative = distribution.LogCumulativeDistribution(1);

        Assert.Equal(1d / 3d, mass, 1e-8);
        Assert.Equal(5d / 6d, cumulative, 1e-8);
        Assert.Equal(Math.Log(1d / 3d), logMass, 1e-8);
        Assert.Equal(Math.Log(5d / 6d), logCumulative, 1e-8);
    }

    [Theory]
    [InlineData(0.1)]
    [InlineData(0.5)]
    [InlineData(0.9)]
    public void Quantile_ReturnsSmallestOutcomeReachingProbability_WhenProbabilityIsValid(double probability)
    {
        var distribution = new NegativeHypergeometricDistribution<int, double>(2, 2, 1);

        var quantile = distribution.Quantile(probability);
        var cumulative = distribution.CumulativeDistribution(quantile);
        var previousCumulative = distribution.CumulativeDistribution(quantile - 1);

        Assert.True(cumulative >= probability - 1e-10);
        Assert.True(previousCumulative < probability);
    }

    [Fact]
    public void Distribution_ReturnsZeroMassAndExpectedCumulativeProbability_WhenOutsideSupport()
    {
        var distribution = new NegativeHypergeometricDistribution<int, double>(2, 2, 1);

        var belowMass = distribution.ProbabilityMass(-1);
        var belowCumulative = distribution.CumulativeDistribution(-1);
        var aboveMass = distribution.ProbabilityMass(3);
        var aboveCumulative = distribution.CumulativeDistribution(3);

        Assert.Equal(0d, belowMass);
        Assert.Equal(0d, belowCumulative);
        Assert.Equal(0d, aboveMass);
        Assert.Equal(1d, aboveCumulative);
    }
}
