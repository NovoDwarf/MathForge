using MathForge.Distributions.Univariate.Continuous.PowerFunction;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.PowerFunction;

public sealed class PowerFunctionDistribution_Probability_Tests
{
    [Fact]
    public void Probability_MatchesIndependentFormula()
    {
        var distribution = new PowerFunctionDistribution<double>(2, 1, 5);

        var density = distribution.ProbabilityDensity(3d);
        var cumulative = distribution.CumulativeDistribution(3d);

        Assert.Equal(0.25, density, 1e-10);
        Assert.Equal(0.25, cumulative, 1e-10);
        Assert.Equal(Math.Log(density), distribution.LogProbabilityDensity(3d), 1e-10);
        Assert.Equal(Math.Log(cumulative), distribution.LogCumulativeDistribution(3d), 1e-10);
    }

    [Fact]
    public void Probability_HandlesBoundsAndInvalidParameters()
    {
        var distribution = new PowerFunctionDistribution<double>(2, 1, 5);

        var outside = distribution.ProbabilityDensity(0d);
        var lower = distribution.CumulativeDistribution(0d);
        var upper = distribution.CumulativeDistribution(6d);

        Assert.Equal(0d, outside);
        Assert.Equal(0d, lower);
        Assert.Equal(1d, upper);
        Assert.ThrowsAny<ArgumentException>(() => new PowerFunctionDistribution<double>(0));
        Assert.ThrowsAny<ArgumentException>(() => distribution.Quantile(-0.1));
    }

    [Theory]
    [InlineData(0.1)]
    [InlineData(0.5)]
    [InlineData(0.9)]
    public void Quantile_InvertsCumulativeProbability(double probability)
    {
        var distribution = new PowerFunctionDistribution<double>(2, 1, 5);

        var quantile = distribution.Quantile(probability);

        Assert.Equal(probability, distribution.CumulativeDistribution(quantile), 1e-10);
    }

}