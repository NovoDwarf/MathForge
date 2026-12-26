using MathForge.Distributions.Univariate.Continuous.UQuadratic;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.UQuadratic;

public sealed class UQuadraticDistribution_Probability_Tests
{
    [Fact]
    public void Probability_MatchesIndependentFormula()
    {
        var distribution = new UQuadraticDistribution<double>(0, 1);

        var density = distribution.ProbabilityDensity(0.25);
        var cumulative = distribution.CumulativeDistribution(0.25);

        Assert.Equal(0.75, density, 1e-10);
        Assert.Equal(0.4375, cumulative, 1e-10);
        Assert.Equal(Math.Log(density), distribution.LogProbabilityDensity(0.25), 1e-10);
        Assert.Equal(Math.Log(cumulative), distribution.LogCumulativeDistribution(0.25), 1e-10);
    }

    [Fact]
    public void Probability_HandlesBoundsAndInvalidParameters()
    {
        var distribution = new UQuadraticDistribution<double>(0, 1);

        var outside = distribution.ProbabilityDensity(-1d);
        var lower = distribution.CumulativeDistribution(-1d);
        var upper = distribution.CumulativeDistribution(2d);

        Assert.Equal(0d, outside);
        Assert.Equal(0d, lower);
        Assert.Equal(1d, upper);
        Assert.ThrowsAny<ArgumentException>(() => new UQuadraticDistribution<double>(0, 0));
        Assert.ThrowsAny<ArgumentException>(() => distribution.Quantile(-0.1));
    }

    [Theory]
    [InlineData(0.1)]
    [InlineData(0.5)]
    [InlineData(0.9)]
    public void Quantile_InvertsCumulativeProbability(double probability)
    {
        var distribution = new UQuadraticDistribution<double>(0, 1);

        var quantile = distribution.Quantile(probability);

        Assert.Equal(probability, distribution.CumulativeDistribution(quantile), 1e-10);
    }

}