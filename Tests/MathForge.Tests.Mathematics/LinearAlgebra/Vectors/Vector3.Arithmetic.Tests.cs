using System.Numerics;
using MathForge.LinearAlgebra.Vectors;
using MathForge.Numerics;
using Xunit;

namespace MathForge.Tests.Mathematics.LinearAlgebra.Vectors;

public class Vector3_Arithmetic_Tests
{
    [Fact]
    public void Vector_RespectsDimension_WhenComputingCrossAndDotProducts()
    {
        var left = new Vector3<int>(1, 2, 3);
        var right = new Vector3<int>(4, 5, 6);

        var cross = Vector3<int>.Cross(left, right);
        var dot = Vector3<int>.Dot(left, right);
        var product = left * right;

        Assert.Equal(new Vector3<int>(-3, 6, -3), cross);
        Assert.Equal(32, dot);
        Assert.Equal(new Vector3<int>(4, 10, 18), product);
        Assert.Equal(0, Vector3<int>.Dot(left, cross));
    }
}
