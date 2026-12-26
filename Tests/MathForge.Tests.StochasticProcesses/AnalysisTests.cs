using MathForge.Random.Generators.SplitMix;
using MathForge.StochasticProcesses;
using MathForge.StochasticProcesses.CountingProcesses;
using Xunit;

namespace MathForge.Tests.StochasticProcesses;

public sealed class AnalysisTests
{
    [Fact]
    public void PeriodicChainHasUniqueStationaryLaw()
    {
        var matrix = new TransitionMatrix<double>(new double[,] { { 0, 1 }, { 1, 0 } }, 0);
       
        Assert.All(matrix.StationaryDistribution(), p => Assert.Equal(0.5, p, 12));
        Assert.ThrowsAny<ArithmeticException>(matrix.MeanAbsorptionTimes);
    }

    [Fact]
    public void MultipleAbsorbingStatesDoNotDefineUniqueStationaryLaw()
    {
        var matrix = new TransitionMatrix<double>(new double[,] { { 1, 0 }, { 0, 1 } }, 0);
      
        Assert.ThrowsAny<ArithmeticException>(matrix.StationaryDistribution);
    }

    [Fact]
    public void GeometricWaitingTimeIsReciprocalExitProbability()
    {
        var matrix = new TransitionMatrix<double>(new double[,] { { 0.75, 0.25 }, { 0, 1 } }, 0);
        var times = matrix.MeanAbsorptionTimes();
      
        Assert.Equal(4, times[0], 12);
        Assert.Equal(0, times[1], 12);
        Assert.Equal(1, matrix.StationaryDistribution()[1], 12);
    }

    [Fact]
    public void JumpRespectsBoundaryAndAbsorption()
    {
        var random = new SplitMix64(42);
        
        Assert.Equal((0L, double.PositiveInfinity), BirthDeathProcess.Next(random, 0, 0, 0));
        Assert.Equal(1, BirthDeathProcess.Next(random, 0, 2, 0).State);
        Assert.Equal(0, BirthDeathProcess.Next(random, 1, 0, 2).State);
        Assert.Throws<ArgumentOutOfRangeException>(() => BirthDeathProcess.Next(random, 0, 1, 1));
        Assert.Throws<OverflowException>(() => RandomWalk.Next(random, long.MaxValue, 1));
    }
}
