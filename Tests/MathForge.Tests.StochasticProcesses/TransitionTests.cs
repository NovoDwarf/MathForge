using MathForge.Random.Generators.SplitMix;
using MathForge.StochasticProcesses;
using MathForge.StochasticProcesses.Diffusion;
using Xunit;

namespace MathForge.Tests.StochasticProcesses;

public sealed class TransitionTests
{
    [Fact]
    public void AbsorptionIncludesBoundaryConditionsAndRepeatedVisits()
    {
        var matrix = new TransitionMatrix<double>(new double[,] { { 1, 0, 0 }, { 0.25, 0.25, 0.5 }, { 0, 0, 1 } }, 0);
        var p = matrix.AbsorptionProbabilities(2);
        Assert.Equal(0, p[0], 12);
        Assert.Equal(2.0 / 3, p[1], 12);
        Assert.Equal(1, p[2], 12);
        Assert.Throws<ArgumentException>(() => matrix.AbsorptionProbabilities(1));
    }

    [Fact]
    public void JumpTimeScalesInverselyWithRate()
    {
        var slow = new ContinuousMarkovChain<int>([1, 2], new double[,] { { 0, 2 }, { 0, 0 } });
        var fast = new ContinuousMarkovChain<int>([1, 2], new double[,] { { 0, 4 }, { 0, 0 } });
        var first = slow.Next(1, new SplitMix64(17));
        Assert.Equal(2, first.State);
        Assert.True(first.WaitingTime > 0);
        Assert.Equal(first.WaitingTime / 2, fast.Next(1, new SplitMix64(17)).WaitingTime);
        Assert.Equal((2, double.PositiveInfinity), slow.Next(2, new SplitMix64(17)));
    }

    [Fact]
    public void MilsteinUsesTheSameIncrementAsEuler()
    {
        Assert.Equal(3.75, ItoStep.EulerMaruyama(2, 0.25, 0.75, 1, 2));
        Assert.Equal(4.0625, ItoStep.Milstein(2, 0.25, 0.75, 1, 2, 1));
        Assert.Equal(3.75, ItoStep.Milstein(2, 0.25, 0.75, 1, 2, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => ItoStep.EulerMaruyama(1, 0, 1, 0, 1));
    }
}
