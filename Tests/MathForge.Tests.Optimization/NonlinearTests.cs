using MathForge.Optimization.LeastSquares;
using Xunit;

namespace MathForge.Tests.Optimization;

public sealed class NonlinearTests
{
    [Fact]
    public void NonfiniteJacobianIsAnArithmeticFailure()
    {
        Assert.Throws<ArithmeticException>(() => NonlinearLeastSquares.GaussNewton(
            (x, r) => r[0] = x[0], (_, j) => j[0] = double.NaN, [1], 1));
    }

    [Fact]
    public void GaussNewtonRetriesAfterNonfiniteResidual()
    {
        static void Residuals(ReadOnlySpan<double> point, Span<double> residuals)
            => residuals[0] = point[0] < 0 ? double.NaN : point[0];

        var fit = NonlinearLeastSquares.GaussNewton(Residuals, (_, j) => j[0] = 0.5, [1], 1);
        Assert.True(fit.Converged);
        Assert.Equal(0, fit.Value);
        Assert.Equal(1, fit.Iterations);
    }

    [Fact]
    public void FitsCoupledNonlinearResiduals()
    {
        static void Residuals(ReadOnlySpan<double> x, Span<double> r)
        {
            r[0] = x[0] * x[0] - 4;
            r[1] = x[0] + x[1] - 5;
            r[2] = x[1] - 3;
        }

        static void Jacobian(ReadOnlySpan<double> x, Span<double> j)
        {
            j[0] = 2 * x[0];
            j[1] = 0;
            j[2] = 1;
            j[3] = 1;
            j[4] = 0;
            j[5] = 1;
        }

        var fits = new[]
        {
            NonlinearLeastSquares.GaussNewton(Residuals, Jacobian, [0.1, 0], 3),
            NonlinearLeastSquares.LevenbergMarquardt(Residuals, Jacobian, [0.1, 0], 3)
        };
        foreach (var fit in fits)
        {
            Assert.True(fit.Converged);
            Assert.Equal(2, fit.Point[0], 7);
            Assert.Equal(3, fit.Point[1], 7);
            Assert.Equal(0, fit.Value, 12);
        }
    }

    [Fact]
    public void DampingHandlesUnderdeterminedSystem()
    {
        var fit = NonlinearLeastSquares.LevenbergMarquardt((x, r) => r[0] = x[0] + x[1] - 4,
            (_, j) => j.Fill(1), [0, 0], 1);
        Assert.True(fit.Converged);
        Assert.All(fit.Point, value => Assert.Equal(2, value, 7));
    }
}
