using MathForge.Distributions.Univariate.Discrete.PowerLaw;

namespace MathForge.Tests.Probability.Distributions.Univariate.Discrete.PowerLaw;

public sealed class ZetaDistribution_Probability_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticMassAndCumulativeProbability_WhenEvaluatedInsideSupport()
    {
        var distribution = new ZetaDistribution<int, double>(2d);

        var mass = distribution.ProbabilityMass(1);
        var cumulative = distribution.CumulativeDistribution(1);
        var logMass = distribution.LogProbabilityMass(1);
        var logCumulative = distribution.LogCumulativeDistribution(1);

        Assert.Equal(6d / (Math.PI * Math.PI), mass, 1e-8);
        Assert.Equal(6d / (Math.PI * Math.PI), cumulative, 1e-8);
        Assert.Equal(Math.Log(6d / (Math.PI * Math.PI)), logMass, 1e-8);
        Assert.Equal(Math.Log(6d / (Math.PI * Math.PI)), logCumulative, 1e-8);
    }

    [Theory]
    [InlineData(0.1)]
    [InlineData(0.5)]
    [InlineData(0.9)]
    public void Quantile_ReturnsSmallestOutcomeReachingProbability_WhenProbabilityIsValid(double probability)
    {
        var distribution = new ZetaDistribution<int, double>(2d);

        var quantile = distribution.Quantile(probability);
        var cumulative = distribution.CumulativeDistribution(quantile);
        var previousCumulative = distribution.CumulativeDistribution(quantile - 1);

        Assert.True(cumulative >= probability - 1e-10);
        Assert.True(previousCumulative < probability);
    }

    [Fact]
    public void Distribution_ReturnsZeroMassAndExpectedCumulativeProbability_WhenOutsideSupport()
    {
        var distribution = new ZetaDistribution<int, double>(2d);

        var belowMass = distribution.ProbabilityMass(0);
        var belowCumulative = distribution.CumulativeDistribution(0);

        Assert.Equal(0d, belowMass);
        Assert.Equal(0d, belowCumulative);
    }
}
