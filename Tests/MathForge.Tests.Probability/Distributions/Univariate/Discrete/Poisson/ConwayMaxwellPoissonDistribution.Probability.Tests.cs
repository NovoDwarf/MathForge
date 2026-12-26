using MathForge.Distributions.Univariate.Discrete.Poisson;
using MathForge.Random.Generators.SplitMix;

namespace MathForge.Tests.Probability.Distributions.Univariate.Discrete.Poisson;

public sealed class ConwayMaxwellPoissonDistribution_Probability_Tests
{
    [Fact]
    public void Distribution_MatchesIndependentlyNormalizedSeries()
    {
        const double lambda = 4;
        const double nu = 2;
        var distribution = new ConwayMaxwellPoissonDistribution<long, double>(lambda, nu);
        var weights = new double[50];
        weights[0] = 1;
        for (var index = 1; index < weights.Length; index++)
            weights[index] = weights[index - 1] * lambda / (index * index);
        var normalization = weights.Sum();
        var expectedMean = weights.Select((value, index) => index * value).Sum() / normalization;
        var expectedVariance = weights.Select((value, index) => Math.Pow(index - expectedMean, 2) * value).Sum() / normalization;

        var mass = distribution.ProbabilityMass(2);
        var cumulative = distribution.CumulativeDistribution(2);

        Assert.Equal(weights[2] / normalization, mass, 1e-12);
        Assert.Equal(weights.Take(3).Sum() / normalization, cumulative, 1e-12);
        Assert.Equal(expectedMean, distribution.Mean, 1e-12);
        Assert.Equal(expectedVariance, distribution.Variance, 1e-12);
    }

    [Fact]
    public void Distribution_ReducesToPoissonAndGeometricInSpecialCases()
    {
        var poisson = new PoissonDistribution<long, double>(3);
        var equidispersed = new ConwayMaxwellPoissonDistribution<long, double>(3, 1);
        var geometric = new ConwayMaxwellPoissonDistribution<long, double>(0.5, 0);

        var mass = equidispersed.ProbabilityMass(3);
        var geometricMass = geometric.ProbabilityMass(3);
        var geometricCdf = geometric.CumulativeDistribution(3);

        Assert.Equal(poisson.ProbabilityMass(3), mass);
        Assert.Equal(poisson.CumulativeDistribution(3), equidispersed.CumulativeDistribution(3));
        Assert.Equal(0.0625, geometricMass, 1e-12);
        Assert.Equal(0.9375, geometricCdf, 1e-12);
        Assert.Equal(1, geometric.Mean);
        Assert.Equal(2, geometric.Variance);
    }

    [Theory]
    [InlineData(0.1)]
    [InlineData(0.5)]
    [InlineData(0.9)]
    [InlineData(0.999999)]
    public void Quantile_IsTheFirstCountReachingTheRequestedProbability(double probability)
    {
        var distribution = new ConwayMaxwellPoissonDistribution<long, double>(3, 1.5);

        var count = distribution.Quantile(probability);

        Assert.True(distribution.CumulativeDistribution(count) >= probability);
        Assert.True(distribution.CumulativeDistribution(count - 1) < probability);
    }

    [Fact]
    public void Sample_IsReproducibleAndNonnegative()
    {
        var distribution = new ConwayMaxwellPoissonDistribution<long, double>(2, 0.8);
        var first = new SplitMix64(23);
        var second = new SplitMix64(23);

        var samples = Enumerable.Range(0, 100).Select(_ => distribution.Sample(first)).ToArray();
        var repeated = Enumerable.Range(0, 100).Select(_ => distribution.Sample(second)).ToArray();

        Assert.Equal(samples, repeated);
        Assert.All(samples, outcome => Assert.True(outcome >= 0));
    }

    [Fact]
    public void Constructor_RejectsNonnormalizableAndOutOfBudgetLaws()
    {
        // Arrange / Act
        var nonnormalizable = Record.Exception(() => new ConwayMaxwellPoissonDistribution<long, double>(1, 0));
        var enormousMode = Record.Exception(() => new ConwayMaxwellPoissonDistribution<long, double>(10, 0.01));

        Assert.IsAssignableFrom<ArgumentException>(nonnormalizable);
        Assert.IsType<ArithmeticException>(enormousMode);
    }

    [Fact]
    public void Distribution_ZeroIntensityIsDegenerate()
    {
        var distribution = new ConwayMaxwellPoissonDistribution<long, double>(0, 2);

        var upper = distribution.Quantile(1);
        var mass = distribution.ProbabilityMass(0);

        Assert.Equal(0L, upper);
        Assert.Equal(1, mass);
        Assert.Equal(0, distribution.Mean);
        Assert.Equal(0, distribution.Variance);
    }
}
