using MathForge.Numerics.Logarithmic;
using Xunit;

namespace MathForge.Tests.Mathematics.Numerics.Logarithmic;

public sealed class LogMatrix_Semiring_Tests
{
    [Fact]
    public void Multiply_AbsorbsLogZero_WhenMatricesAreUpperTriangular()
    {
        const double zero = double.NegativeInfinity;
        const double infinity = double.PositiveInfinity;
        var left = new[] { zero, infinity, 123d, 0d };
        var right = new[] { infinity, zero, 456d, zero };
        var destination = new double[4];

        LogMatrix.MultiplyUpperTriangular(left, right, destination, 2);

        Assert.True(double.IsNegativeInfinity(destination[0]));
        Assert.True(double.IsNegativeInfinity(destination[1]));
        Assert.True(double.IsNegativeInfinity(destination[3]));
        Assert.Equal(0d, destination[2]);
    }

    [Fact]
    public void LogMatrix_RejectsOnlyPartialOverlap_WhenBuffersShareStorage()
    {
        var buffer = new[] { 0d, 0d, 0d, 0d, 0d };
        var original = (double[])buffer.Clone();
        var same = new[] { 0d, 0d, 0d, 0d };

        var error = Assert.Throws<ArgumentException>(() =>
            LogMatrix.AddScaledUpperTriangular(buffer.AsSpan(1, 4), buffer.AsSpan(0, 4), 0d, 2));
        LogMatrix.AddScaledUpperTriangular(same, same, 0d, 2);

        Assert.Equal("destination", error.ParamName);
        Assert.Equal(original, buffer);
        Assert.Equal(Math.Log(2d), same[0], 14);
        Assert.Equal(Math.Log(2d), same[1], 14);
        Assert.Equal(Math.Log(2d), same[3], 14);
        Assert.Equal(0d, same[2]);
    }

    [Fact]
    public void Scale_AvoidsNaN_WhenScalingInfiniteSourceByLogZero()
    {
        var source = new[] { double.PositiveInfinity };
        var destination = new[] { 5d };

        LogMatrix.AddScaledUpperTriangular(destination, source, double.NegativeInfinity, 1);

        Assert.Equal(5d, destination[0]);
    }
}
