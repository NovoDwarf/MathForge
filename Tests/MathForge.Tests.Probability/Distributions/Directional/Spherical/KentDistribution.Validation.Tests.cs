using MathForge.Distributions.Directional.Spherical;

namespace MathForge.Tests.Probability.Distributions.Directional.Spherical;

public sealed class KentDistribution_Validation_Tests
{
    [Theory]
    [InlineData(0d, 0d, "kappa", "Kappa must be greater than 0.")]
    [InlineData(1d, -0.1d, "beta", "Beta must be greater than or equal to 0.")]
    [InlineData(1d, 0.5d, "beta", "Beta must satisfy 2 * Beta < Kappa.")]
    public void Constructor_ReportsNameAndMessage_WhenScalarParametersAreInvalid(double kappa, double beta, string paramName, string message)
    {
        double[] meanDirection = [1d, 0d, 0d];
        double[] majorAxis = [0d, 1d, 0d];

        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => new KentDistribution(kappa, beta, meanDirection, majorAxis));

        Assert.Equal(paramName, exception.ParamName);
        Assert.StartsWith(message, exception.Message);

    }

    [Theory]
    [InlineData(double.NaN, 0d, "kappa")]
    [InlineData(1d, double.PositiveInfinity, "beta")]
    public void Constructor_ThrowsArgumentException_WhenParametersAreNonFinite(double kappa, double beta, string paramName)
    {
        double[] meanDirection = [1d, 0d, 0d];
        double[] majorAxis = [0d, 1d, 0d];

        var exception = Assert.Throws<ArgumentException>(() => new KentDistribution(kappa, beta, meanDirection, majorAxis));

        Assert.Equal(paramName, exception.ParamName);
        Assert.StartsWith($"{char.ToUpperInvariant(paramName[0])}{paramName[1..]} must be finite.", exception.Message);
    }

    [Fact]
    public void Constructor_ReportsCollectionArgument_WhenDirectionIsNonFinite()
    {
        double[] meanDirection = [1d, 0d, 0d];
        double[] majorAxis = [0d, double.NaN, 0d];

        var exception = Assert.Throws<ArgumentException>(() => new KentDistribution(1d, 0d, meanDirection, majorAxis));

        Assert.Equal("majorAxis", exception.ParamName);
        Assert.StartsWith("Direction must contain finite values.", exception.Message);
    }

    [Fact]
    public void Constructor_ThrowsArgumentException_WhenAxesAreNotOrthogonal()
    {
        double[] meanDirection = [1d, 0d, 0d];
        double[] majorAxis = [1d, 0d, 0d];

        var exception = Assert.Throws<ArgumentException>(() => new KentDistribution(1d, 0d, meanDirection, majorAxis));

        Assert.Equal("majorAxis", exception.ParamName);
        Assert.StartsWith("MajorAxis must be orthogonal to MeanDirection.", exception.Message);
    }
}
