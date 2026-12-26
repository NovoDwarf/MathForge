using MathForge.Distributions.Univariate.Continuous.Beta;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Beta;

public sealed class KumaraswamyDistribution_Probability_Tests
{
    [Fact]
    public void Probability_MatchesIndependentFormula()
    {
        var distribution = new KumaraswamyDistribution<double>(2, 3);

        var density = distribution.ProbabilityDensity(0.5);
        var cumulative = distribution.CumulativeDistribution(0.5);

        Assert.Equal(1.6875, density, 1e-10);
        Assert.Equal(1 - Math.Pow(0.75, 3), cumulative, 1e-10);
        Assert.Equal(Math.Log(density), distribution.LogProbabilityDensity(0.5), 1e-10);
        Assert.Equal(Math.Log(cumulative), distribution.LogCumulativeDistribution(0.5), 1e-10);
    }

    [Fact]
    public void Probability_HandlesBoundsAndInvalidParameters()
    {
        var distribution = new KumaraswamyDistribution<double>(2, 3);

        var outside = distribution.ProbabilityDensity(-1d);
        var lower = distribution.CumulativeDistribution(-1d);
        var upper = distribution.CumulativeDistribution(2d);

        Assert.Equal(0d, outside);
        Assert.Equal(0d, lower);
        Assert.Equal(1d, upper);
        Assert.ThrowsAny<ArgumentException>(() => new KumaraswamyDistribution<double>(0, 1));
        Assert.ThrowsAny<ArgumentException>(() => distribution.Quantile(-0.1));
    }

    [Theory]
    [InlineData(0.1)]
    [InlineData(0.5)]
    [InlineData(0.9)]
    public void Quantile_InvertsCumulativeProbability(double probability)
    {
        var distribution = new KumaraswamyDistribution<double>(2, 3);

        var quantile = distribution.Quantile(probability);

        Assert.Equal(probability, distribution.CumulativeDistribution(quantile), 1e-10);
    }

}