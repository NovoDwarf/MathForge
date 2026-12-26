using MathForge.LinearAlgebra.Matrices;
using MathForge.Numerical.LinearAlgebra.Decompositions;
using Xunit;

namespace MathForge.Tests.Numerical.LinearAlgebra.Decompositions;

public class LuDecomposition_Factorization_Tests
{
    [Fact]
    public void Lu_ReconstructsPermutedInputAndSolves_WhenUsingPartialPivoting()
    {
        var matrix = new Matrix<double>(3, 3, [0, 2, 1, 1, -2, -3, 2, 3, 1]);

        var factors = LuDecomposition<double>.Factor(matrix);
        var product = factors.Lower() * factors.Upper();
        var solution = factors.Solve([7, -12, 11]);
        var reconstructedRightHandSide = matrix.Multiply(solution);

        for (var row = 0; row < matrix.Rows; row++)
        for (var column = 0; column < matrix.Columns; column++)
            Assert.Equal(matrix[factors.Permutation[row], column], product[row, column], 10);
        Assert.Equal(1d, solution[0], 10);
        Assert.Equal(2d, solution[1], 10);
        Assert.Equal(3d, solution[2], 10);
        Assert.Equal(-7d, factors.Determinant(), 10);
        Assert.Equal(7d, reconstructedRightHandSide[0], 10);
        Assert.Equal(-12d, reconstructedRightHandSide[1], 10);
        Assert.Equal(11d, reconstructedRightHandSide[2], 10);
        Assert.Equal(new double[] { 0, 2, 1, 1, -2, -3, 2, 3, 1 }, matrix.AsSpan().ToArray());
    }

    [Fact]
    public void Lu_RejectsMatrix_WhenSingularNonSquareOrNonFinite()
    {
        var singular = new Matrix<double>(2, 2, [1, 2, 2, 4]);
        var rectangular = new Matrix<double>(2, 3);
        var nonFinite = new Matrix<double>(1, 1, [double.NaN]);

        var singularError = Record.Exception(() => LuDecomposition<double>.Factor(singular));
        var rectangularError = Record.Exception(() => LuDecomposition<double>.Factor(rectangular));
        var nonFiniteError = Record.Exception(() => LuDecomposition<double>.Factor(nonFinite));

        Assert.IsType<ArithmeticException>(singularError);
        Assert.IsType<ArgumentException>(rectangularError);
        Assert.IsType<ArgumentException>(nonFiniteError);
    }
}
