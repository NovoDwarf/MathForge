using System.Numerics;
using MathForge.LinearAlgebra.Vectors;
using MathForge.Numerics;
using Xunit;

namespace MathForge.Tests.Mathematics.LinearAlgebra.Vectors;

public class Vector4_Arithmetic_Tests
{
    [Fact]
    public void Geometry_UsesAllComponents_WhenVectorHasFourDimensions()
    {
        var vector = new Vector4<float>(1, 2, 2, 4);

        var length = vector.Length<double>();
        var squared = vector.LengthSquared;
        var normalized = vector.Normalize<double>();

        Assert.Equal(5d, length, 12);
        Assert.Equal(25f, squared);
        Assert.Equal(new Vector4<double>(0.2, 0.4, 0.4, 0.8), normalized);
    }
}
