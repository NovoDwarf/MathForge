using MathForge.LinearAlgebra.Matrices;
using MathForge.Numerical.LinearAlgebra.Decompositions;
using Xunit;

namespace MathForge.Tests.Numerical.LinearAlgebra.Decompositions;

public class CholeskyDecomposition_Solve_Tests
{
    [Fact]
    public void Solve_RejectsRightHandSide_WhenInvalid()
    {
        var factors = CholeskyDecomposition<double>.Factor(Matrix<double>.Identity(2));

        var badLength = Record.Exception(() => factors.Solve([1]));
        var badValue = Record.Exception(() => factors.Solve([1, double.NaN]));

        Assert.IsType<ArgumentException>(badLength);
        Assert.IsType<ArgumentException>(badValue);
    }

    [Fact]
    public void Factorize_RejectsMatrix_WhenNonFiniteOrNonSquare()
    {
        var nonFinite = new Matrix<double>(1, 1, [double.PositiveInfinity]);
        var nonSquare = new Matrix<double>(2, 1);

        var finiteError = Record.Exception(() => CholeskyDecomposition<double>.Factor(nonFinite));
        var shapeError = Record.Exception(() => CholeskyDecomposition<double>.Factor(nonSquare));

        Assert.IsType<ArgumentException>(finiteError);
        Assert.IsType<ArgumentException>(shapeError);
    }
}
