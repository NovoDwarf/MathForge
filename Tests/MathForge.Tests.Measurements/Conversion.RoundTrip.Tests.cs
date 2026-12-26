using MathForge.Measurements.Conversions;

namespace MathForge.Tests.Measurements;

public sealed class Conversion_RoundTrip_Tests
{
    [Fact]
    public void LinearConversion_RoundTrips_WhenConvertedInBothDirections()
    {
        var conversion = new LinearConversion<double>(0.01);

        var canonical = conversion.ToCanonical(250);
        var original = conversion.FromCanonical(2.5);

        Assert.Equal(2.5, canonical);
        Assert.Equal(250, original);
    }

    [Fact]
    public void AffineConversion_RoundTrips_WhenConvertedInBothDirections()
    {
        var conversion = new AffineConversion<double>(1, 273.15);

        var canonical = conversion.ToCanonical(0);
        var original = conversion.FromCanonical(273.15);

        Assert.Equal(273.15, canonical);
        Assert.Equal(0, original);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void Conversion_RejectsFactor_WhenInvalid(double factor)
    {
        var linearError = Record.Exception(() => new LinearConversion<double>(factor));
        var affineError = Record.Exception(() => new AffineConversion<double>(factor, 0));

        Assert.IsType<ArgumentOutOfRangeException>(linearError);
        Assert.IsType<ArgumentOutOfRangeException>(affineError);
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void AffineConversion_RejectsOffset_WhenInvalid(double offset)
    {
        var error = Record.Exception(() => new AffineConversion<double>(1, offset));

        Assert.IsType<ArgumentOutOfRangeException>(error);
    }
}

