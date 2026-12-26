using MathForge.Distributions.Univariate.Continuous.RaisedCosine;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.RaisedCosine;

public sealed class RaisedCosineDistribution_Probability_Tests
{
    [Fact]
    public void Probability_MatchesIndependentFormula()
    {
        var distribution = new RaisedCosineDistribution<double>(2, 2);

        var density = distribution.ProbabilityDensity(1d);
        var cumulative = distribution.CumulativeDistribution(1d);

        Assert.Equal(0.25, density, 1e-10);
        Assert.Equal(0.25 - 1 / (2 * Math.PI), cumulative, 1e-10);
        Assert.Equal(Math.Log(density), distribution.LogProbabilityDensity(1d), 1e-10);
        Assert.Equal(Math.Log(cumulative), distribution.LogCumulativeDistribution(1d), 1e-10);
    }

    [Fact]
    public void Probability_HandlesBoundsAndInvalidParameters()
    {
        var distribution = new RaisedCosineDistribution<double>(2, 2);

        var outside = distribution.ProbabilityDensity(-1d);
        var lower = distribution.CumulativeDistribution(-1d);
        var upper = distribution.CumulativeDistribution(5d);

        Assert.Equal(0d, outside);
        Assert.Equal(0d, lower);
        Assert.Equal(1d, upper);
        Assert.ThrowsAny<ArgumentException>(() => new RaisedCosineDistribution<double>(0, 0));
        Assert.ThrowsAny<ArgumentException>(() => distribution.Quantile(-0.1));
    }

    [Theory]
    [InlineData(0.1)]
    [InlineData(0.5)]
    [InlineData(0.9)]
    public void Quantile_InvertsCumulativeProbability(double probability)
    {
        var distribution = new RaisedCosineDistribution<double>(2, 2);

        var quantile = distribution.Quantile(probability);

        Assert.Equal(probability, distribution.CumulativeDistribution(quantile), 1e-10);
    }

}