using MathForge.Distributions.Univariate.Discrete.FractalParabolic;

namespace MathForge.Tests.Probability.Distributions.Univariate.Discrete.FractalParabolic;

public sealed class FractalParabolicDistribution_Probability_Tests
{
    [Fact]
    public void Probability_MatchesIndependentFormula()
    {
        var distribution = new FractalParabolicDistribution<int, double>(3, -1, 0);

        var density = distribution.ProbabilityMass(2);
        var cumulative = distribution.CumulativeDistribution(2);

        Assert.Equal(3d / 11, density, 1e-10);
        Assert.Equal(9d / 11, cumulative, 1e-10);
        Assert.Equal(Math.Log(density), distribution.LogProbabilityMass(2), 1e-10);
        Assert.Equal(Math.Log(cumulative), distribution.LogCumulativeDistribution(2), 1e-10);
    }

    [Fact]
    public void Probability_HandlesBoundsAndInvalidParameters()
    {
        var distribution = new FractalParabolicDistribution<int, double>(3, -1, 0);

        var outside = distribution.ProbabilityMass(0);
        var lower = distribution.CumulativeDistribution(0);
        var upper = distribution.CumulativeDistribution(4);

        Assert.Equal(0d, outside);
        Assert.Equal(0d, lower);
        Assert.Equal(1d, upper);
        Assert.ThrowsAny<ArgumentException>(() => new FractalParabolicDistribution<int, double>(0, 0, 0));
        Assert.ThrowsAny<ArgumentException>(() => distribution.Quantile(-0.1));
    }

    [Theory]
    [InlineData(0.13)]
    [InlineData(0.47)]
    [InlineData(0.83)]
    public void Quantile_ReturnsFirstCountReachingProbability(double probability)
    {
        var distribution = new FractalParabolicDistribution<int, double>(3, -1, 0);

        var quantile = distribution.Quantile(probability);

        Assert.True(distribution.CumulativeDistribution(quantile) >= probability);
        Assert.True(distribution.CumulativeDistribution(quantile - 1) < probability);
    }

}