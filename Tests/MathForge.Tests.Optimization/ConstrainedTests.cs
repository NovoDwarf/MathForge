using MathForge.LinearAlgebra.Matrices;
using MathForge.Optimization.Global;
using MathForge.Optimization.Linear;
using MathForge.Random.Generators.SplitMix;
using Xunit;

namespace MathForge.Tests.Optimization;

public sealed class ConstrainedTests
{
    [Fact]
    public void SimplexDoesNotRoundAwayTheTighterConstraint()
    {
        var matrix = new Matrix<double>(2, 1, [1, 1]);
        var tighter = double.BitDecrement(1d);
        var result = Simplex.Maximize(matrix, [1, tighter], [1]);
        Assert.Equal(LinearProgramStatus.Optimal, result.Status);
        Assert.Equal(tighter, result.Point[0]);
    }

    [Fact]
    public void SimplexReportsTheInvalidInput()
    {
        var matrix = new Matrix<double>(1, 1, [1]);
        Assert.Throws<ArgumentException>("bounds", () => Simplex.Maximize(matrix, [double.NaN], [1]));
        Assert.Throws<ArgumentOutOfRangeException>("objective", () => Simplex.Maximize(matrix, [1], [double.PositiveInfinity]));

        matrix[0, 0] = double.NegativeInfinity;
        Assert.Throws<ArgumentException>("constraints", () => Simplex.Maximize(matrix, [1], [1]));
    }

    [Fact]
    public void SimplexRejectsOverflowDuringPivot()
    {
        var matrix = new Matrix<double>(1, 2, [0.5, 1]);
        Assert.Throws<ArithmeticException>(() => Simplex.Maximize(matrix, [double.MaxValue], [1, 0]));
    }

    [Fact]
    public void EvolutionReportsTheLowerBoundParameter()
    {
        Assert.Throws<ArgumentOutOfRangeException>("lower", () =>
            DifferentialEvolution.Minimize(x => x[0], [double.NaN], [1], new SplitMix64(13)));
    }

    [Fact]
    public void SimplexFindsOptimumAndRespectsBudget()
    {
        var a = new Matrix<double>(3, 2, [1, 1, 1, 0, 0, 1]);
        var result = Simplex.Maximize(a, [4, 2, 3], [3, 2]);
        Assert.Equal(LinearProgramStatus.Optimal, result.Status);
        Assert.Equal(new double[] { 2, 2 }, result.Point);
        Assert.Equal(10, result.Value);
        Assert.Equal(LinearProgramStatus.IterationLimit, Simplex.Maximize(a, [4, 2, 3], [3, 2], maxIterations: 1).Status);
    }

    [Fact]
    public void PhaseOneSeparatesFeasibilityFromBoundedness()
    {
        var a = new Matrix<double>(2, 1, [-1, 1]);
        var result = Simplex.Maximize(a, [-2, 3], [-1]);
        Assert.Equal(LinearProgramStatus.Optimal, result.Status);
        Assert.Equal(-2, result.Value);
        Assert.Equal(LinearProgramStatus.Infeasible, Simplex.Maximize(a, [-4, 3], [1]).Status);
        Assert.Equal(LinearProgramStatus.Unbounded, Simplex.Maximize(new Matrix<double>(1, 1, [-1]), [-2], [1]).Status);
    }

    [Fact]
    public void EquivalentRowScalesAndRedundantBoundsPreserveOptimum()
    {
        var a = new Matrix<double>(3, 1, [-1, -2, 1e-14]);
        var result = Simplex.Maximize(a, [-1, -2, 3e-14], [1]);
        Assert.Equal(LinearProgramStatus.Optimal, result.Status);
        Assert.Equal(3, result.Value, 12);
    }

    [Fact]
    public void EvolutionKeepsFixedCoordinatesAndReplaysSeed()
    {
        static double Loss(ReadOnlySpan<double> x) => (x[0] - 0.3) * (x[0] - 0.3) + x[1] * x[1];
        var first = DifferentialEvolution.Minimize(Loss, [-1, 2], [1, 2], new SplitMix64(13));
        var second = DifferentialEvolution.Minimize(Loss, [-1, 2], [1, 2], new SplitMix64(13));
        Assert.True(first.Converged);
        Assert.Equal(0.3, first.Point[0], 4);
        Assert.Equal(2, first.Point[1]);
        Assert.Equal(first.Point, second.Point);
    }
}
