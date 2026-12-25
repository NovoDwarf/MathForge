using MathForge.Distributions.Directional.Spherical;

namespace MathForge.Tests.Probability.Distributions.Directional.Spherical;

public sealed class KentDistribution_Validation_Tests
{
    [Theory]
    [InlineData(0d, 0d, "Kappa", "Kappa must be greater than 0.")]
    [InlineData(1d, -0.1d, "Beta", "Beta must be greater than or equal to 0.")]
    [InlineData(1d, 0.5d, "Beta", "Beta must satisfy 2 * Beta < Kappa.")]
    public void Constructor_ReportsNameAndMessage_WhenScalarParametersAreInvalid(double kappa, double beta, string paramName, string message)
    {
        var distribution = new KentDistribution();
        double[] meanDirection = [1d, 0d, 0d];
        double[] majorAxis = [0d, 1d, 0d];

        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => distribution.Set(kappa, beta, meanDirection, majorAxis));

        Assert.Equal(paramName, exception.ParamName);
        Assert.StartsWith(message, exception.Message);
       
        if (beta == 0.5d)
            Assert.Null(exception.ActualValue);
    }

    [Theory]
    [InlineData(double.NaN, 0d, "Kappa")]
    [InlineData(1d, double.PositiveInfinity, "Beta")]
    public void Constructor_ThrowsArgumentException_WhenParametersAreNonFinite(double kappa, double beta, string paramName)
    {
        var distribution = new KentDistribution();
        double[] meanDirection = [1d, 0d, 0d];
        double[] majorAxis = [0d, 1d, 0d];

        var exception = Assert.Throws<ArgumentException>(() => distribution.Set(kappa, beta, meanDirection, majorAxis));

        Assert.Equal(paramName, exception.ParamName);
        Assert.StartsWith($"{paramName} must be finite.", exception.Message);
    }

    [Fact]
    public void Constructor_ReportsCollectionArgument_WhenDirectionIsNonFinite()
    {
        var distribution = new KentDistribution();
        double[] meanDirection = [1d, 0d, 0d];
        double[] majorAxis = [0d, double.NaN, 0d];

        var exception = Assert.Throws<ArgumentException>(() => distribution.Set(1d, 0d, meanDirection, majorAxis));

        Assert.Equal("MajorAxis", exception.ParamName);
        Assert.StartsWith("Direction must contain finite values.", exception.Message);
    }

    [Fact]
    public void Constructor_ThrowsArgumentException_WhenAxesAreNotOrthogonal()
    {
        var distribution = new KentDistribution();
        double[] meanDirection = [1d, 0d, 0d];
        double[] majorAxis = [1d, 0d, 0d];

        var exception = Assert.Throws<ArgumentException>(() => distribution.Set(1d, 0d, meanDirection, majorAxis));

        Assert.Equal("MajorAxis", exception.ParamName);
        Assert.StartsWith("MajorAxis must be orthogonal to MeanDirection.", exception.Message);
    }
}
