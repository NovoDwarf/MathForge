using MathForge.LinearAlgebra.Matrices;
using MathForge.Numerical.LinearAlgebra.Decompositions;
using Xunit;

namespace MathForge.Tests.Numerical.LinearAlgebra.Decompositions;

public class CholeskyDecomposition_Factorization_Tests
{
    [Fact]
    public void Cholesky_ReconstructsAndSolves_WhenMatrixIsPositiveDefinite()
    {
        var matrix = new Matrix<double>(3, 3, [4, 12, -16, 12, 37, -43, -16, -43, 98]);

        var factors = CholeskyDecomposition<double>.Factor(matrix);
        var lower = factors.Lower();
        var product = lower * lower.Transpose();
        var result = factors.Solve([-20, -43, 192]);
        var reconstructedRightHandSide = matrix.Multiply(result);

        Assert.Equal(new double[] { 2, 0, 0, 6, 1, 0, -8, 5, 3 }, lower.AsSpan().ToArray());
        Assert.Equal(matrix.AsSpan().ToArray(), product.AsSpan().ToArray());
        Assert.Equal(1d, result[0], 10);
        Assert.Equal(2d, result[1], 10);
        Assert.Equal(3d, result[2], 10);
        Assert.Equal(36d, factors.Determinant(), 10);
        Assert.Equal(-20d, reconstructedRightHandSide[0], 10);
        Assert.Equal(-43d, reconstructedRightHandSide[1], 10);
        Assert.Equal(192d, reconstructedRightHandSide[2], 10);
        Assert.Equal(new double[] { 4, 12, -16, 12, 37, -43, -16, -43, 98 }, matrix.AsSpan().ToArray());
    }

    [Fact]
    public void Cholesky_RejectsMatrix_WhenNonSymmetricOrIndefinite()
    {
        var nonSymmetric = new Matrix<double>(2, 2, [1, 2, 3, 4]);
        var indefinite = new Matrix<double>(2, 2, [1, 2, 2, 1]);

        var symmetryError = Record.Exception(() => CholeskyDecomposition<double>.Factor(nonSymmetric));
        var definitenessError = Record.Exception(() => CholeskyDecomposition<double>.Factor(indefinite));

        Assert.IsType<ArgumentException>(symmetryError);
        Assert.IsType<ArithmeticException>(definitenessError);
    }
}
