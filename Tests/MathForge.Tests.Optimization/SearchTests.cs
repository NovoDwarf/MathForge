using MathForge.Intervals;
using MathForge.Optimization;
using MathForge.Optimization.Multivariate;
using Xunit;

namespace MathForge.Tests.Optimization;

public sealed class SearchTests
{
    [Fact]
    public void TinyObjectiveImprovementsRemainSignificant()
    {
        static double Objective(double x) => 1e-20 * (x - 0.25) * (x - 0.25);

        var interval = new Interval<double>(0, 1);
        var brent = BrentSearch.Minimize(Objective, interval);
        var golden = GoldenSectionSearch.Minimize(Objective, interval, tolerance: 1e-13);
        Assert.Equal(0.25, brent.Point, 9);
        Assert.Equal(0.25, golden.Point, 9);
    }

    [Fact]
    public void GoldenSectionStopsAtAdjacentFloatsEvenWithZeroTolerance()
    {
        var upper = float.BitIncrement(1f);
        var result = GoldenSectionSearch.Maximize(x => x, new Interval<float>(1f, upper), tolerance: 0f);
        Assert.True(result.Converged);
        Assert.Equal(upper, result.Point);
        Assert.Equal(0, result.Iterations);
    }

    [Fact]
    public void GradientConvergenceRespectsExplicitAbsoluteTolerance()
    {
        var result = GradientSearch.GradientDescent(x => x[0] * x[0] / 2, (x, g) => g[0] = x[0],
            [1e-14], tolerance: 1e-16);
        Assert.True(result.Converged);
        Assert.Equal(1, result.Iterations);
        Assert.Equal(0, result.Point[0]);
    }

    [Fact]
    public void GoldenSectionChecksBothExtremaAndTheIterationBudget()
    {
        var interval = new Interval<double>(-2, 3);
        var minimum = GoldenSectionSearch.Minimize(x => x, interval);
        var maximum = GoldenSectionSearch.Maximize(x => x, interval);
        Assert.True(minimum.Converged);
        Assert.True(maximum.Converged);
        Assert.Equal(-2, minimum.Point);
        Assert.Equal(3, maximum.Point);

        var limited = GoldenSectionSearch.Minimize(x => x * x, interval, tolerance: 0.0, maxIterations: 1);
        Assert.False(limited.Converged);
        Assert.Equal(1, limited.Iterations);
    }

    [Theory]
    [InlineData(0.37, 0.37)]
    [InlineData(-5, -2)]
    [InlineData(9, 3)]
    public void BrentFindsBoundedMinimum(double center, double expected)
    {
        var result = BrentSearch.Minimize(x => (x - center) * (x - center), new Interval<double>(-2, 3));
        Assert.True(result.Converged);
        Assert.Equal(expected, result.Point, 8);
    }

    private static double Loss(ReadOnlySpan<double> x)
        => (x[0] - 3) * (x[0] - 3) + 3 * (x[1] + 1) * (x[1] + 1);

    private static void Gradient(ReadOnlySpan<double> x, Span<double> g)
    {
        g[0] = 2 * (x[0] - 3);
        g[1] = 6 * (x[1] + 1);
    }

    [Fact]
    public void GradientDescentBacktracksOutsideTheObjectiveDomain()
    {
        static double Objective(ReadOnlySpan<double> point)
            => point[0] < 0 ? double.NaN : point[0] * point[0];

        var result = GradientSearch.GradientDescent(Objective, (x, g) => g[0] = 2 * x[0], [1]);
        Assert.True(result.Converged);
        Assert.Equal(0, result.Value);
        Assert.Equal(1, result.Iterations);
    }

    [Fact]
    public void SearchesPreserveInitialPointAndRecoverMinimum()
    {
        double[] start = [-3, 5];
        var results = new[]
        {
            GradientSearch.GradientDescent(Loss, Gradient, start),
            GradientSearch.Bfgs(Loss, Gradient, start),
            GradientSearch.Lbfgs(Loss, Gradient, start, memory: 2),
            GradientSearch.ConjugateGradient(Loss, Gradient, start),
            NelderMead.Minimize(Loss, start)
        };

        foreach (var result in results)
        {
            Assert.True(result.Converged);
            Assert.Equal(3, result.Point[0], 6);
            Assert.Equal(-1, result.Point[1], 6);
            Assert.Equal(Loss(result.Point), result.Value);
        }

        Assert.Equal(new double[] { -3, 5 }, start);
    }

    [Fact]
    public void BfgsTracksCurvedRosenbrockValley()
    {
        static double Rosenbrock(ReadOnlySpan<double> x)
        {
            var residual = x[1] - x[0] * x[0];
            return (1 - x[0]) * (1 - x[0]) + 100 * residual * residual;
        }

        static void Derivative(ReadOnlySpan<double> x, Span<double> g)
        {
            g[1] = 200 * (x[1] - x[0] * x[0]);
            g[0] = 2 * (x[0] - 1) - 2 * x[0] * g[1];
        }

        var result = GradientSearch.Bfgs(Rosenbrock, Derivative, [-1.2, 1]);
        Assert.True(result.Converged);
        Assert.All(result.Point, coordinate => Assert.Equal(1, coordinate, 6));

        var limited = GradientSearch.Lbfgs(Rosenbrock, Derivative, [-1.2, 1], memory: 3);
        Assert.True(limited.Converged);
        Assert.All(limited.Point, coordinate => Assert.Equal(1, coordinate, 6));
    }

    [Fact]
    public void ReportsIterationLimit()
    {
        Assert.False(NelderMead.Minimize(Loss, [1, 2], maxIterations: 1).Converged);
        Assert.False(GradientSearch.Bfgs(Loss, Gradient, [1, 2], maxIterations: 1).Converged);
        Assert.False(BrentSearch.Minimize(x => x * x, new Interval<double>(-1, 2), maxIterations: 1).Converged);
    }
}
