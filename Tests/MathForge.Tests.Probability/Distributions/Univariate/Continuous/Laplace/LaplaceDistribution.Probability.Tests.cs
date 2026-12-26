using MathForge.Distributions.Univariate.Continuous.Laplace;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Laplace;

public sealed class LaplaceDistribution_Probability_Tests
{
    [Fact]
    public void Probability_MatchesIndependentFormula()
    {
        var distribution = new LaplaceDistribution<double>(2, 3);

        var density = distribution.ProbabilityDensity(2d);
        var cumulative = distribution.CumulativeDistribution(2d);

        Assert.Equal(1d / 6, density, 1e-10);
        Assert.Equal(0.5, cumulative, 1e-10);
        Assert.Equal(Math.Log(density), distribution.LogProbabilityDensity(2d), 1e-10);
        Assert.Equal(Math.Log(cumulative), distribution.LogCumulativeDistribution(2d), 1e-10);
    }

    [Fact]
    public void Probability_HandlesBoundsAndInvalidParameters()
    {
        var distribution = new LaplaceDistribution<double>(2, 3);

        var outside = distribution.ProbabilityDensity(double.NegativeInfinity);
        var lower = distribution.CumulativeDistribution(double.NegativeInfinity);
        var upper = distribution.CumulativeDistribution(double.PositiveInfinity);

        Assert.Equal(0d, outside);
        Assert.Equal(0d, lower);
        Assert.Equal(1d, upper);
        Assert.ThrowsAny<ArgumentException>(() => new LaplaceDistribution<double>(0, 0));
        Assert.ThrowsAny<ArgumentException>(() => distribution.Quantile(-0.1));
    }

    [Theory]
    [InlineData(0.1)]
    [InlineData(0.5)]
    [InlineData(0.9)]
    public void Quantile_InvertsCumulativeProbability(double probability)
    {
        var distribution = new LaplaceDistribution<double>(2, 3);

        var quantile = distribution.Quantile(probability);

        Assert.Equal(probability, distribution.CumulativeDistribution(quantile), 1e-10);
    }

}