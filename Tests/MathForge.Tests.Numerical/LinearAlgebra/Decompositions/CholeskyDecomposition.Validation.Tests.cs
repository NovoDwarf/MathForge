using MathForge.LinearAlgebra.Matrices;
using MathForge.Numerical.LinearAlgebra.Decompositions;
using Xunit;

namespace MathForge.Tests.Numerical.LinearAlgebra.Decompositions;

public sealed class CholeskyDecomposition_Validation_Tests
{
    [Fact]
    public void Factorize_ThrowsArithmeticException_WhenFiniteInputOverflows()
    {
        var matrix = new Matrix<double>(2, 2, [double.Epsilon, double.MaxValue, double.MaxValue, double.MaxValue]);

        var exception = Assert.Throws<ArithmeticException>(() => CholeskyDecomposition<double>.Factor(matrix));

        Assert.Equal("Cholesky factorization exceeded the numeric range.", exception.Message);
    }
}
