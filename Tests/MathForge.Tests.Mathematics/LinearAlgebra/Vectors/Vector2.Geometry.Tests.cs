using System.Numerics;
using MathForge.LinearAlgebra.Vectors;
using MathForge.Numerics;
using Xunit;

namespace MathForge.Tests.Mathematics.LinearAlgebra.Vectors;

public class Vector2_Geometry_Tests
{
    [Fact]
    public void Vector_ReturnsFloatingResults_WhenComputingLengthAndNormalization()
    {
        var vector = new Vector2<int>(3, 4);

        var length = vector.Length<double>();
        var normalized = vector.Normalize<double>();

        Assert.Equal(5d, length, 12);
        Assert.Equal(0.6d, normalized.X, 12);
        Assert.Equal(0.8d, normalized.Y, 12);
    }

    [Fact]
    public void Normalize_AvoidsOverflow_WhenFiniteComponentsAreLarge()
    {
        var vector = new Vector2<double>(double.MaxValue, double.MaxValue);

        var success = Vector2<double>.TryNormalize(vector, out Vector2<double> normalized);

        Assert.True(success);
        Assert.Equal(Math.Sqrt(0.5), normalized.X, 12);
        Assert.Equal(Math.Sqrt(0.5), normalized.Y, 12);
    }

    [Fact]
    public void Normalize_HandlesSpecialValues_WhenInputIsZeroOrNonFinite()
    {
        var zero = Vector2<float>.Zero;
        var invalid = new Vector2<float>(float.PositiveInfinity, 1);

        var zeroResult = Vector2<float>.TryNormalize(zero, out Vector2<float> normalized);
        var invalidResult = invalid.Normalize<float>();

        Assert.False(zeroResult);
        Assert.Equal(Vector2<float>.Zero, normalized);
        Assert.True(float.IsNaN(invalidResult.X));
        Assert.True(float.IsNaN(invalidResult.Y));
    }

    [Fact]
    public void Vector_UsesRequestedPrecision_WhenComputingDistanceAndLerp()
    {
        var start = new Vector2<int>(0, 0);
        var end = new Vector2<int>(3, 4);

        var distance = Vector2<int>.Distance<Half>(start, end);
        var midpoint = Vector2<int>.Lerp(start, end, 0.5);

        Assert.Equal((Half)5, distance);
        Assert.Equal(new Vector2<double>(1.5, 2), midpoint);
    }
}
