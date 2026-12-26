using MathForge.Distributions.Multivariate.Continuous;

namespace MathForge.Tests.Probability.Distributions.Multivariate.Continuous;

public sealed class NormalGammaDistribution_Parameters_Tests
{
    [Theory]
    [InlineData(double.NaN, 1, 1, 1)]
    [InlineData(0, 0, 1, 1)]
    [InlineData(0, 1, -1, 1)]
    [InlineData(0, 1, 1, double.PositiveInfinity)]
    public void Constructor_RejectsInvalidParameters(double mu, double kappa, double alpha, double beta)
    {
        // Arrange / Act
        var exception = Record.Exception(() => new NormalGammaDistribution(mu, kappa, alpha, beta));

        // Assert
        Assert.IsAssignableFrom<ArgumentException>(exception);
    }

    [Fact]
    public void Moments_UseGammaRateAndConditionalPrecision()
    {
        // Arrange
        var distribution = new NormalGammaDistribution(3, 2, 4, 5);

        // Act
        var mean = distribution.Mean;
        var covariance = distribution.Covariance;

        // Assert
        Assert.Equal([3d, 0.8d], mean);
        Assert.Equal(5d / 6, covariance[0, 0], 12);
        Assert.Equal(0.16, covariance[1, 1], 12);
        Assert.Equal(0, covariance[0, 1]);
    }
}
