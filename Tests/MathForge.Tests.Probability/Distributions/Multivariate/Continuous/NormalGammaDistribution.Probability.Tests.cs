using MathForge.Abstractions;
using MathForge.Distributions.Multivariate.Continuous;
using MathForge.Random.Generators.SplitMix;

namespace MathForge.Tests.Probability.Distributions.Multivariate.Continuous;

public sealed class NormalGammaDistribution_Probability_Tests
{
    [Fact]
    public void Density_IsConditionalNormalTimesGamma()
    {
        // Arrange
        var distribution = new NormalGammaDistribution(0, 1, 1, 1);

        // Act
        var density = distribution.ProbabilityDensity([0, 2]);
        var logDensity = distribution.LogProbabilityDensity([0, 2]);

        // Assert
        Assert.Equal(Math.Exp(-2) / Math.Sqrt(Math.PI), density, 12);
        Assert.Equal(Math.Log(density), logDensity, 12);
        Assert.Equal(0, distribution.ProbabilityDensity([0, -1]));
    }

    [Fact]
    public void Sample_UsesDistributionContract()
    {
        // Arrange
        IDistribution<double[]> distribution = new NormalGammaDistribution(2, 3, 4, 5);
        var random = new SplitMix64(42);

        // Act
        var sample = distribution.Sample(random);

        // Assert
        Assert.Equal(2, sample.Length);
        Assert.True(double.IsFinite(sample[0]));
        Assert.True(sample[1] > 0);
    }
}
