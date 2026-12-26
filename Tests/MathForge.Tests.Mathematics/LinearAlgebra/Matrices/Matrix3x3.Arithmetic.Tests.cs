using MathForge.LinearAlgebra.Matrices;
using Xunit;

namespace MathForge.Tests.Mathematics.LinearAlgebra.Matrices;

public class Matrix3x3_Arithmetic_Tests
{
    private static readonly int[] expected = [14, 14, 17, 14, 17, 6, 17, 6, 61];
    private static readonly int[] expectedArray = [2, 4, 6, 0, 2, 8, 10, 12, 0];

    [Fact]
    public void MatrixOperations_ReturnKnownResults_WhenAppliedToSampleMatrices()
    {
        var matrix = new Matrix3x3<int>(1, 2, 3, 0, 1, 4, 5, 6, 0);

        var product = matrix * matrix.Transpose();
        var determinant = matrix.Determinant;
        var arithmetic = ((matrix + Matrix3x3<int>.Identity) - Matrix3x3<int>.Identity) * 2;

        Assert.Equal(1, determinant);
        Assert.Equal(expected, product.ToMatrix().AsSpan().ToArray());
        Assert.Equal(expectedArray, arithmetic.ToMatrix().AsSpan().ToArray());
    }
}
