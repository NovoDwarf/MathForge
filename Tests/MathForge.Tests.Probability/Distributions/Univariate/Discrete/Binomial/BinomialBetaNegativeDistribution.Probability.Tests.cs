using MathForge.Distributions.Univariate.Discrete.Binomial;

namespace MathForge.Tests.Probability.Distributions.Univariate.Discrete.Binomial;

public sealed class BinomialBetaNegativeDistribution_Probability_Tests
{
    [Fact]
    public void Probability_MatchesIndependentFormula()
    {
        var distribution = new BinomialBetaNegativeDistribution<int, double>(1, 1, 1);

        var density = distribution.ProbabilityMass(2);
        var cumulative = distribution.CumulativeDistribution(2);

        Assert.Equal(1d / 12, density, 1e-10);
        Assert.Equal(0.75, cumulative, 1e-10);
        Assert.Equal(Math.Log(density), distribution.LogProbabilityMass(2), 1e-10);
        Assert.Equal(Math.Log(cumulative), distribution.LogCumulativeDistribution(2), 1e-10);
    }

    [Fact]
    public void Probability_HandlesBoundsAndInvalidParameters()
    {
        var distribution = new BinomialBetaNegativeDistribution<int, double>(1, 1, 1);

        var outside = distribution.ProbabilityMass(-1);
        var lower = distribution.CumulativeDistribution(-1);


        Assert.Equal(0d, outside);
        Assert.Equal(0d, lower);

        Assert.ThrowsAny<ArgumentException>(() => new BinomialBetaNegativeDistribution<int, double>(0, 1, 1));
        Assert.ThrowsAny<ArgumentException>(() => distribution.Quantile(-0.1));
    }

    [Theory]
    [InlineData(0.13)]
    [InlineData(0.47)]
    [InlineData(0.83)]
    public void Quantile_ReturnsFirstCountReachingProbability(double probability)
    {
        var distribution = new BinomialBetaNegativeDistribution<int, double>(1, 1, 1);

        var quantile = distribution.Quantile(probability);

        Assert.True(distribution.CumulativeDistribution(quantile) >= probability);
        Assert.True(distribution.CumulativeDistribution(quantile - 1) < probability);
    }

}