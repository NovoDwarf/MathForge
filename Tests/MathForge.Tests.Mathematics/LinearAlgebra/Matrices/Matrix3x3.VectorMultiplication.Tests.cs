using MathForge.LinearAlgebra.Matrices;
using MathForge.LinearAlgebra.Vectors;
using Xunit;

namespace MathForge.Tests.Mathematics.LinearAlgebra.Matrices;

public class Matrix3x3_VectorMultiplication_Tests
{
    [Fact]
    public void Multiply_UsesRowMajorOrder_WhenOperandIsColumnVector()
    {
        var matrix = new Matrix3x3<int>(1, 2, 3, 4, 5, 6, 7, 8, 9);
        var vector = new Vector3<int>(1, 2, 3);

        var result = matrix * vector;

        Assert.Equal(new Vector3<int>(14, 32, 50), result);
    }
}
