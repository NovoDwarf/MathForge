using MathForge.Distributions.Univariate.Discrete.Binomial;

namespace MathForge.Tests.Probability.Distributions.Univariate.Discrete.Binomial;

public sealed class BinomialNegativeExtendedDistribution_Probability_Tests
{
    [Fact]
    public void Probability_MatchesIndependentFormula()
    {
        var distribution = new BinomialNegativeExtendedDistribution<int, double>(1, -0.5, 0.5);

        var density = distribution.ProbabilityMass(1);
        var cumulative = distribution.CumulativeDistribution(1);

        Assert.Equal(0.25 / (1 - Math.Sqrt(0.5)), density, 1e-10);
        Assert.Equal(0.25 / (1 - Math.Sqrt(0.5)), cumulative, 1e-10);
        Assert.Equal(Math.Log(density), distribution.LogProbabilityMass(1), 1e-10);
        Assert.Equal(Math.Log(cumulative), distribution.LogCumulativeDistribution(1), 1e-10);
    }

    [Fact]
    public void Probability_HandlesBoundsAndInvalidParameters()
    {
        var distribution = new BinomialNegativeExtendedDistribution<int, double>(1, -0.5, 0.5);

        var outside = distribution.ProbabilityMass(0);
        var lower = distribution.CumulativeDistribution(0);


        Assert.Equal(0d, outside);
        Assert.Equal(0d, lower);

        Assert.ThrowsAny<ArgumentException>(() => new BinomialNegativeExtendedDistribution<int, double>(1, 0, 0.5));
        Assert.ThrowsAny<ArgumentException>(() => distribution.Quantile(-0.1));
    }

    [Theory]
    [InlineData(0.13)]
    [InlineData(0.47)]
    [InlineData(0.83)]
    public void Quantile_ReturnsFirstCountReachingProbability(double probability)
    {
        var distribution = new BinomialNegativeExtendedDistribution<int, double>(1, -0.5, 0.5);

        var quantile = distribution.Quantile(probability);

        Assert.True(distribution.CumulativeDistribution(quantile) >= probability);
        Assert.True(distribution.CumulativeDistribution(quantile - 1) < probability);
    }

    [Fact]
    public void CriticalCase_MatchesClosedFormTail()
    {
        var distribution = new BinomialNegativeExtendedDistribution<int, double>(1, -0.5, 0);

        var mass = distribution.ProbabilityMass(2);
        var cumulative = distribution.CumulativeDistribution(2);

        Assert.Equal(0.125, mass, 1e-10);
        Assert.Equal(0.625, cumulative, 1e-10);
    }
    [Fact]
    public void CriticalQuantile_RespectsRepresentableByteRange()
    {
        var law = new BinomialNegativeExtendedDistribution<byte, double>(1, -0.5, 0);
        const double probability = 0.96;

        var quantile = law.Quantile(probability);

        Assert.True(law.CumulativeDistribution(quantile) >= probability);
        Assert.True(law.CumulativeDistribution((byte)(quantile - 1)) < probability);
        Assert.Throws<OverflowException>(() => law.Quantile(0.999));
    }
}