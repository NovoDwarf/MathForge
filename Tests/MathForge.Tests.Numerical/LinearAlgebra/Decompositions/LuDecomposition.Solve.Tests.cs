using MathForge.LinearAlgebra.Matrices;
using MathForge.Numerical.LinearAlgebra.Decompositions;
using Xunit;

namespace MathForge.Tests.Numerical.LinearAlgebra.Decompositions;

public class LuDecomposition_Solve_Tests
{
    [Fact]
    public void Solve_RejectsRightHandSide_WhenInvalid()
    {
        var factors = LuDecomposition<double>.Factor(Matrix<double>.Identity(2));

        var badLength = Record.Exception(() => factors.Solve([1]));
        var badValue = Record.Exception(() => factors.Solve([1, double.PositiveInfinity]));

        Assert.IsType<ArgumentException>(badLength);
        Assert.IsType<ArgumentException>(badValue);
    }
}
