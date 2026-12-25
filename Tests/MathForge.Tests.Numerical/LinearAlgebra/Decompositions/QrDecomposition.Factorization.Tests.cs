using MathForge.LinearAlgebra.Matrices;
using MathForge.Numerical.LinearAlgebra.Decompositions;
using Xunit;

namespace MathForge.Tests.Numerical.LinearAlgebra.Decompositions;

public class QrDecomposition_Factorization_Tests
{
    [Fact]
    public void Qr_ReconstructsAndSolvesLeastSquares_WhenMatrixIsTall()
    {
        var matrix = new Matrix<double>(3, 2, [1, 0, 1, 1, 1, 2]);

        var factors = QrDecomposition<double>.Factor(matrix);
        var orthogonal = factors.Orthogonal();
        var reconstruction = orthogonal * factors.Upper();
        var gram = orthogonal.Transpose() * orthogonal;
        var result = factors.Solve([1, 2, 2]);
        var predicted = matrix.Multiply(result);
        var normalResidual = matrix.Transpose().Multiply([predicted[0] - 1, predicted[1] - 2, predicted[2] - 2]);

        for (var row = 0; row < matrix.Rows; row++)
        for (var column = 0; column < matrix.Columns; column++)
            Assert.Equal(matrix[row, column], reconstruction[row, column], 10);
        
        Assert.Equal(1d, gram[0, 0], 10);
        Assert.Equal(0d, gram[0, 1], 10);
        Assert.Equal(0d, gram[1, 0], 10);
        Assert.Equal(1d, gram[1, 1], 10);
        Assert.Equal(7d / 6d, result[0], 10);
        Assert.Equal(0.5d, result[1], 10);
        Assert.Equal(0d, normalResidual[0], 10);
        Assert.Equal(0d, normalResidual[1], 10);
        Assert.Equal(new double[] { 1, 0, 1, 1, 1, 2 }, matrix.AsSpan().ToArray());
    }

    [Fact]
    public void Qr_RejectsMatrix_WhenRankDeficientOrWide()
    {
        var dependent = new Matrix<double>(3, 2, [1, 2, 2, 4, 3, 6]);
        var wide = new Matrix<double>(2, 3);

        var rankError = Record.Exception(() => QrDecomposition<double>.Factor(dependent, 1e-12));
        var shapeError = Record.Exception(() => QrDecomposition<double>.Factor(wide));

        Assert.IsType<ArithmeticException>(rankError);
        Assert.IsType<ArgumentException>(shapeError);
    }
}
