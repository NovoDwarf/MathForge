using MathForge.LinearAlgebra.Matrices;
using MathForge.LinearAlgebra.Vectors;
using Xunit;

namespace MathForge.Tests.Mathematics.LinearAlgebra.Matrices;

public class Matrix4x4_VectorMultiplication_Tests
{
    [Fact]
    public void Multiply_UsesRowMajorOrder_WhenOperandIsColumnVector()
    {
        var matrix = new Matrix4x4<int>(1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16);
        var vector = new Vector4<int>(1, 2, 3, 4);

        var result = matrix * vector;

        Assert.Equal(new Vector4<int>(30, 70, 110, 150), result);
    }
}
