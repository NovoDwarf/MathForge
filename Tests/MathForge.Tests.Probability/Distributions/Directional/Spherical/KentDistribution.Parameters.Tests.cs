using MathForge.Distributions.Directional.Spherical;

namespace MathForge.Tests.Probability.Distributions.Directional.Spherical;

public sealed class KentDistribution_Parameters_Tests
{
    [Fact]
    public void Directions_AreOwnedAndNormalized()
    {
        // Arrange
        double[] direction = [2, 0, 0];
        double[] axis = [0, 3, 0];
        var distribution = new KentDistribution(3, 0.8, direction, axis);

        // Act
        direction[0] = 0;
        axis[1] = 0;
        distribution.MeanDirection[0] = 0;
        distribution.MajorAxis[1] = 0;

        // Assert
        Assert.Equal([1d, 0d, 0d], distribution.MeanDirection);
        Assert.Equal([0d, 1d, 0d], distribution.MajorAxis);
        Assert.Equal(distribution.ProbabilityDensity([1d, 0d, 0d]), Math.Exp(3 - distribution.LogNormalizationConstant), 10);
    }
}
