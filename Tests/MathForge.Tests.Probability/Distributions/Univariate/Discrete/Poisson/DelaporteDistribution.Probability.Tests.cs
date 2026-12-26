using MathForge.Distributions.Univariate.Discrete.Poisson;

namespace MathForge.Tests.Probability.Distributions.Univariate.Discrete.Poisson;

public sealed class DelaporteDistribution_Probability_Tests
{
    [Fact]
    public void Probability_MatchesIndependentFormula()
    {
        var distribution = new DelaporteDistribution<int, double>(1, 1, 0.5);

        var density = distribution.ProbabilityMass(1);
        var cumulative = distribution.CumulativeDistribution(1);

        Assert.Equal(0.75 * Math.Exp(-1), density, 1e-10);
        Assert.Equal(1.25 * Math.Exp(-1), cumulative, 1e-10);
        Assert.Equal(Math.Log(density), distribution.LogProbabilityMass(1), 1e-10);
        Assert.Equal(Math.Log(cumulative), distribution.LogCumulativeDistribution(1), 1e-10);
    }

    [Fact]
    public void Probability_HandlesBoundsAndInvalidParameters()
    {
        var distribution = new DelaporteDistribution<int, double>(1, 1, 0.5);

        var outside = distribution.ProbabilityMass(-1);
        var lower = distribution.CumulativeDistribution(-1);


        Assert.Equal(0d, outside);
        Assert.Equal(0d, lower);

        Assert.ThrowsAny<ArgumentException>(() => new DelaporteDistribution<int, double>(-1, 1, 0.5));
        Assert.ThrowsAny<ArgumentException>(() => distribution.Quantile(-0.1));
    }

    [Theory]
    [InlineData(0.13)]
    [InlineData(0.47)]
    [InlineData(0.83)]
    public void Quantile_ReturnsFirstCountReachingProbability(double probability)
    {
        var distribution = new DelaporteDistribution<int, double>(1, 1, 0.5);

        var quantile = distribution.Quantile(probability);

        Assert.True(distribution.CumulativeDistribution(quantile) >= probability);
        Assert.True(distribution.CumulativeDistribution(quantile - 1) < probability);
    }

}