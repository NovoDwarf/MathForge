using MathForge.LinearAlgebra.Matrices;
using Xunit;

namespace MathForge.Tests.Mathematics.LinearAlgebra.Matrices;

public class Matrix2x2_Arithmetic_Tests
{
    private static readonly int[] expected = [5, 11, 11, 25];
    private static readonly int[] expectedArray = [2, 4, 6, 8];

    [Fact]
    public void MatrixOperations_ReturnKnownResults_WhenAppliedToSampleMatrices()
    {
        var matrix = new Matrix2x2<int>(1, 2, 3, 4);

        var product = matrix * matrix.Transpose();
        var determinant = matrix.Determinant;
        var arithmetic = ((matrix + Matrix2x2<int>.Identity) - Matrix2x2<int>.Identity) * 2;

        Assert.Equal(-2, determinant);
        Assert.Equal(expected, product.ToMatrix().AsSpan().ToArray());
        Assert.Equal(expectedArray, arithmetic.ToMatrix().AsSpan().ToArray());
    }
}
