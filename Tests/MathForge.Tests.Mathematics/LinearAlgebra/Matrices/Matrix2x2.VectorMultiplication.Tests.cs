using MathForge.LinearAlgebra.Matrices;
using MathForge.LinearAlgebra.Vectors;
using Xunit;

namespace MathForge.Tests.Mathematics.LinearAlgebra.Matrices;

public class Matrix2x2_VectorMultiplication_Tests
{
    [Fact]
    public void Multiply_UsesRowMajorOrder_WhenOperandIsColumnVector()
    {
        var matrix = new Matrix2x2<int>(1, 2, 3, 4);
        var vector = new Vector2<int>(1, 2);

        var result = matrix * vector;

        Assert.Equal(new Vector2<int>(5, 11), result);
    }
}
