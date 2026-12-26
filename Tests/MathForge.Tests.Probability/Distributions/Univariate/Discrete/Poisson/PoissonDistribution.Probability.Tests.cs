using MathForge.Distributions.Univariate.Discrete.Poisson;

namespace MathForge.Tests.Probability.Distributions.Univariate.Discrete.Poisson;

public sealed class PoissonDistribution_Probability_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticMassAndCumulativeProbability_WhenEvaluatedInsideSupport()
    {
        var distribution = new PoissonDistribution<int, double>(2d);

        var mass = distribution.ProbabilityMass(1);
        var cumulative = distribution.CumulativeDistribution(1);
        var logMass = distribution.LogProbabilityMass(1);
        var logCumulative = distribution.LogCumulativeDistribution(1);

        Assert.Equal(2d * Math.Exp(-2d), mass, 1e-8);
        Assert.Equal(3d * Math.Exp(-2d), cumulative, 1e-8);
        Assert.Equal(Math.Log(2d * Math.Exp(-2d)), logMass, 1e-8);
        Assert.Equal(Math.Log(3d * Math.Exp(-2d)), logCumulative, 1e-8);
    }

    [Theory]
    [InlineData(0.1)]
    [InlineData(0.5)]
    [InlineData(0.9)]
    public void Quantile_ReturnsSmallestOutcomeReachingProbability_WhenProbabilityIsValid(double probability)
    {
        var distribution = new PoissonDistribution<int, double>(2d);

        var quantile = distribution.Quantile(probability);
        var cumulative = distribution.CumulativeDistribution(quantile);
        var previousCumulative = distribution.CumulativeDistribution(quantile - 1);

        Assert.True(cumulative >= probability - 1e-10);
        Assert.True(previousCumulative < probability);
    }

    [Fact]
    public void Distribution_ReturnsZeroMassAndExpectedCumulativeProbability_WhenOutsideSupport()
    {
        var distribution = new PoissonDistribution<int, double>(2d);

        var belowMass = distribution.ProbabilityMass(-1);
        var belowCumulative = distribution.CumulativeDistribution(-1);

        Assert.Equal(0d, belowMass);
        Assert.Equal(0d, belowCumulative);
    }
}
