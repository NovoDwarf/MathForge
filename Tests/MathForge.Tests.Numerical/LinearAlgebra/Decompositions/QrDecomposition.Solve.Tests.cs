using MathForge.LinearAlgebra.Matrices;
using MathForge.Numerical.LinearAlgebra.Decompositions;
using Xunit;

namespace MathForge.Tests.Numerical.LinearAlgebra.Decompositions;

public class QrDecomposition_Solve_Tests
{
    [Fact]
    public void Solve_RejectsRightHandSide_WhenInvalid()
    {
        var factors = QrDecomposition<double>.Factor(Matrix<double>.Identity(2));

        var badLength = Record.Exception(() => factors.Solve([1]));
        var badValue = Record.Exception(() => factors.Solve([1, double.NaN]));

        Assert.IsType<ArgumentException>(badLength);
        Assert.IsType<ArgumentException>(badValue);
    }

    [Fact]
    public void Qr_RejectsInput_WhenNonFiniteOrToleranceIsInvalid()
    {
        var nonFinite = new Matrix<double>(1, 1, [double.NaN]);
        var identity = Matrix<double>.Identity(2);

        var finiteError = Record.Exception(() => QrDecomposition<double>.Factor(nonFinite));
        var toleranceError = Record.Exception(() => QrDecomposition<double>.Factor(identity, -1));

        Assert.IsType<ArgumentException>(finiteError);
        Assert.IsType<ArgumentOutOfRangeException>(toleranceError);
    }
}
