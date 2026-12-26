using MathForge.LinearAlgebra.Matrices;
using MathForge.Optimization.LeastSquares;
using Xunit;

namespace MathForge.Tests.Optimization;

public sealed class LinearLeastSquaresTests
{
    [Fact]
    public void WeightedFitUsesWeightsOnceAndKeepsDesignIntact()
    {
        var design = new Matrix<double>(3, 1);
        for (var i = 0; i < 3; i++)
            design[i, 0] = 1;

        var weighted = LinearLeastSquares.SolveWeighted(design, [2, 6, 10], [1, 3, 0]);
        Assert.Equal(5, weighted[0], 12);
        Assert.Equal(6, LinearLeastSquares.Solve(design, [2, 6, 10])[0], 12);
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            LinearLeastSquares.SolveWeighted(design, [2, 6, 10], [1, -1, 0]));
    }

    [Fact]
    public void RecoversInterceptAndSlope()
    {
        var design = new Matrix<double>(3, 2);
        for (var i = 0; i < 3; i++)
        {
            design[i, 0] = 1;
            design[i, 1] = i;
        }

        var coefficients = LinearLeastSquares.Solve(design, [2, 5, 8]);
        Assert.Equal(2, coefficients[0], 12);
        Assert.Equal(3, coefficients[1], 12);
    }
}
