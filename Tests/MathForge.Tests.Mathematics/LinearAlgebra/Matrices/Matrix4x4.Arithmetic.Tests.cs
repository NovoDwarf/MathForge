using MathForge.LinearAlgebra.Matrices;
using Xunit;

namespace MathForge.Tests.Mathematics.LinearAlgebra.Matrices;

public class Matrix4x4_Arithmetic_Tests
{
    private static readonly int[] expected = [4, 6, 0, 0, 6, 10, 0, 0, 0, 0, 41, 30, 0, 0, 30, 36];
    private static readonly int[] expectedArray = [0, 4, 0, 0, 2, 6, 0, 0, 0, 0, 8, 10, 0, 0, 0, 12];

    [Fact]
    public void MatrixOperations_ReturnKnownResults_WhenAppliedToSampleMatrices()
    {
        var matrix = new Matrix4x4<int>(0, 2, 0, 0, 1, 3, 0, 0, 0, 0, 4, 5, 0, 0, 0, 6);

        var product = matrix * matrix.Transpose();
        var determinant = matrix.Determinant;
        var arithmetic = ((matrix + Matrix4x4<int>.Identity) - Matrix4x4<int>.Identity) * 2;

        Assert.Equal(-48, determinant);
        Assert.Equal(expected, product.ToMatrix().AsSpan().ToArray());
        Assert.Equal(expectedArray, arithmetic.ToMatrix().AsSpan().ToArray());
    }
}
