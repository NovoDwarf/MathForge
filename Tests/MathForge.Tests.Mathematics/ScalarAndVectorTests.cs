using MathForge.Geometry.Angles;
using MathForge.LinearAlgebra.Vectors;
using MathForge.Numerics.Scalars;
using Long2 = MathForge.Tests.Mathematics.Generated.Long2;

namespace MathForge.Tests.Mathematics;

public sealed class ScalarAndVectorTests
{
    [Fact]
    public void FromDegrees_ConvertsToRadiansAndBack()
    {
        var angle = Angle.FromDegrees(180);
        Assert.Equal(Math.PI, angle.Radians, 12);
        Assert.Equal(180, angle.Degrees, 12);
    }

    [Theory]
    [InlineData(0f)]
    [InlineData(1f)]
    public void NormalizedFloat_AcceptsEndpoints(float value)
    {
        var normalized = new NormalizedFloat(value);

        Assert.Equal(value, normalized.Value);
    }

    [Theory]
    [InlineData(float.NaN)]
    [InlineData(float.PositiveInfinity)]
    [InlineData(float.NegativeInfinity)]
    [InlineData(-0.01f)]
    [InlineData(1.01f)]
    public void NormalizedFloat_RejectsInvalidValues(float value)
    {
        Action act = () => new NormalizedFloat(value);

        Assert.Throws<ArgumentOutOfRangeException>(act);
    }

    [Theory]
    [InlineData(1e100)]
    [InlineData(1e308)]
    [InlineData(1e-300)]
    [InlineData(double.Epsilon)]
    public void DoubleNormalize_PreservesTypeAndHandlesExtremeMagnitudes(double magnitude)
    {
        var result = new Double2(magnitude, magnitude).Normalize();
        
        Assert.Equal(1 / Math.Sqrt(2), result.X, 12);
        Assert.Equal(1 / Math.Sqrt(2), result.Y, 12);
        Assert.Equal(1, result.Length, 12);
    }

    [Fact]
    public void Normalize_HandlesOtherVectorTypesAndZero()
    {
        var doubleZero = Double2.Zero.Normalize();
        var floatZero = Float2.Zero.Normalize();
        var maximum = new Float2(float.MaxValue, 0f).Normalize();
        var epsilon = new Float2(float.Epsilon, 0f).Normalize();
        var doubleResult = new Double3(0, 0, 10).Normalize();
        var double4Result = new Double4(0, 0, 0, 10).Normalize();

        Assert.Equal(Double2.Zero, doubleZero);
        Assert.Equal(Float2.Zero, floatZero);
        Assert.Equal(1f, maximum.X);
        Assert.Equal(1f, epsilon.X);
        Assert.Equal(1.0, doubleResult.Z);
        Assert.Equal(1.0, double4Result.W);
    }

    [Fact]
    public void IntegerDistances_ExpandBeforeSubtracting()
    {
        var minimum = new Int2(int.MinValue, 0);
        var maximum = new Int2(int.MaxValue, 0);

        const double expected = uint.MaxValue;
        
        Assert.Equal((float)expected, Int2.Distance(minimum, maximum));
        Assert.Equal((float)(expected * expected), Int2.DistanceSquared(minimum, maximum));
        Assert.False(minimum.NearlyEquals(maximum, 1));
        Assert.False(new Long2(long.MinValue, 0).NearlyEquals(new Long2(long.MaxValue, 0), 1));
        Assert.Equal(1f, Long2.Distance(new Long2(long.MaxValue, 0), new Long2(long.MaxValue - 1, 0)));
        Assert.True(float.IsFinite(Long2.Distance(new Long2(long.MinValue, 0), new Long2(long.MaxValue, 0))));
    }

    [Fact]
    public void NearlyEquals_ValidatesToleranceAndHandlesSpecialValues()
    {
        Assert.True(new Double2(double.PositiveInfinity, 0).NearlyEquals(new Double2(double.PositiveInfinity, 0)));
        Assert.False(new Double2(double.NaN, 0).NearlyEquals(new Double2(double.NaN, 0)));
        Assert.False(new Double2(double.PositiveInfinity, 0).NearlyEquals(new Double2(0, 0), 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Int2.Zero.NearlyEquals(Int2.Zero, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Double2.Zero.NearlyEquals(Double2.Zero, double.NaN));
    }
}
