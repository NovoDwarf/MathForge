using MathForge.Distributions.Univariate.Continuous.Reciprocal;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Reciprocal;

public sealed class ReciprocalDistribution_Probability_Tests
{
    [Fact]
    public void Probability_MatchesIndependentFormula()
    {
        var distribution = new ReciprocalDistribution<double>(1, 100);

        var density = distribution.ProbabilityDensity(10d);
        var cumulative = distribution.CumulativeDistribution(10d);

        Assert.Equal(1 / (10 * Math.Log(100)), density, 1e-10);
        Assert.Equal(0.5, cumulative, 1e-10);
        Assert.Equal(Math.Log(density), distribution.LogProbabilityDensity(10d), 1e-10);
        Assert.Equal(Math.Log(cumulative), distribution.LogCumulativeDistribution(10d), 1e-10);
    }

    [Fact]
    public void Probability_HandlesBoundsAndInvalidParameters()
    {
        var distribution = new ReciprocalDistribution<double>(1, 100);

        var outside = distribution.ProbabilityDensity(0d);
        var lower = distribution.CumulativeDistribution(0d);
        var upper = distribution.CumulativeDistribution(101d);

        Assert.Equal(0d, outside);
        Assert.Equal(0d, lower);
        Assert.Equal(1d, upper);
        Assert.ThrowsAny<ArgumentException>(() => new ReciprocalDistribution<double>(1, 1));
        Assert.ThrowsAny<ArgumentException>(() => distribution.Quantile(-0.1));
    }

    [Theory]
    [InlineData(0.1)]
    [InlineData(0.5)]
    [InlineData(0.9)]
    public void Quantile_InvertsCumulativeProbability(double probability)
    {
        var distribution = new ReciprocalDistribution<double>(1, 100);

        var quantile = distribution.Quantile(probability);

        Assert.Equal(probability, distribution.CumulativeDistribution(quantile), 1e-10);
    }

}