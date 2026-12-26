using MathForge.Distributions.Directional.Spherical;

namespace MathForge.Tests.Probability.Distributions.Directional.Spherical;

public sealed class KentDistribution_Probability_Tests
{
    [Fact]
    public void DefaultDistribution_HasAnalyticVonMisesFisherNormalization()
    {
        var distribution = new KentDistribution();

        var normalization = distribution.NormalizationConstant;
        var density = distribution.ProbabilityDensity([1, 0, 0]);

        Assert.Equal(4 * Math.PI * Math.Sinh(1), normalization, 10);
        Assert.Equal(Math.E / normalization, density, 12);
        Assert.Equal([1d, 0d, 0d], distribution.Mode);
        Assert.ThrowsAny<ArgumentException>(() => distribution.ProbabilityDensity([double.NaN, 0, 0]));
    }

    [Fact]
    public void EllipticalDensity_IntegratesToOne()
    {
        var distribution = new KentDistribution(3, 0.8, [1d, 0d, 0d], [0d, 1d, 0d]);
        const int steps = 200;

        var sum = 0d;
        for (var row = 0; row < steps; row++)
        for (var column = 0; column < steps; column++)
        {
            var z = -1 + 2 * (row + 0.5) / steps;
            var radius = Math.Sqrt(1 - z * z);
            var angle = Math.Tau * (column + 0.5) / steps;
            sum += distribution.ProbabilityDensity([z, radius * Math.Cos(angle), radius * Math.Sin(angle)]);
        }
        var integral = sum * 4 * Math.PI / (steps * steps);

        Assert.InRange(integral, 0.9998, 1.0002);
    }
}
