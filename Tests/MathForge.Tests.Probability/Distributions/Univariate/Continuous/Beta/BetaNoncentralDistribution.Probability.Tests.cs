using MathForge.Distributions.Univariate.Continuous.Beta;
using MathForge.Random.Generators.SplitMix;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Beta;

public sealed class BetaNoncentralDistribution_Probability_Tests
{
    [Fact]
    public void Probability_MatchesClosedFormWhenSecondShapeIsOne()
    {
        const double alpha = 2;
        const double noncentrality = 6;
        const double x = 0.4;
        var distribution = new BetaNoncentralDistribution<double>(alpha, 1, noncentrality);
        var expectedCdf = Math.Pow(x, alpha) * Math.Exp(noncentrality / 2 * (x - 1));
        var expectedDensity = expectedCdf * (alpha / x + noncentrality / 2);

        var density = distribution.ProbabilityDensity(x);
        var cumulative = distribution.CumulativeDistribution(x);
        var survival = distribution.SurvivalFunction(x);

        Assert.Equal(expectedDensity, density, 1e-10);
        Assert.Equal(expectedCdf, cumulative, 1e-10);
        Assert.Equal(1 - expectedCdf, survival, 1e-10);
        Assert.Equal(alpha + noncentrality / 2, distribution.ProbabilityDensity(1), 1e-12);
    }

    [Fact]
    public void Probability_ReducesToCentralBetaWhenNoncentralityIsZero()
    {
        var central = new BetaDistribution<double>(2, 3);
        var noncentral = new BetaNoncentralDistribution<double>(2, 3, 0);

        var density = noncentral.ProbabilityDensity(0.3);
        var cumulative = noncentral.CumulativeDistribution(0.3);

        Assert.Equal(central.ProbabilityDensity(0.3), density);
        Assert.Equal(central.CumulativeDistribution(0.3), cumulative);
        Assert.Equal(central.Quantile(0.8), noncentral.Quantile(0.8));
    }

    [Theory]
    [InlineData(0.01)]
    [InlineData(0.5)]
    [InlineData(0.95)]
    public void Quantile_InvertsTheCumulativeProbability(double probability)
    {
        var distribution = new BetaNoncentralDistribution<double>(2, 3, 5);

        var quantile = distribution.Quantile(probability);

        Assert.Equal(probability, distribution.CumulativeDistribution(quantile), 1e-9);
        Assert.InRange(quantile, 0, 1);
    }

    [Fact]
    public void Sample_IsReproducibleAndWithinSupport()
    {
        var distribution = new BetaNoncentralDistribution<double>(2, 3, 4);
        var first = new SplitMix64(42);
        var second = new SplitMix64(42);

        var samples = Enumerable.Range(0, 100).Select(_ => distribution.Sample(first)).ToArray();
        var repeated = Enumerable.Range(0, 100).Select(_ => distribution.Sample(second)).ToArray();

        Assert.Equal(samples, repeated);
        Assert.All(samples, value => Assert.InRange(value, 0, 1));
    }

    [Fact]
    public void Constructor_RejectsInvalidShapeAndNoncentrality()
    {
        // Arrange / Act
        var invalidShape = Record.Exception(() => new BetaNoncentralDistribution<double>(0, 1, 0));
        var invalidNoncentrality = Record.Exception(() => new BetaNoncentralDistribution<double>(1, 1, -1));

        Assert.IsAssignableFrom<ArgumentException>(invalidShape);
        Assert.IsAssignableFrom<ArgumentException>(invalidNoncentrality);
    }
}
