using MathForge.Random.Generators.SplitMix;
using MathForge.StochasticProcesses.CountingProcesses;
using MathForge.StochasticProcesses.Queueing;
using MathForge.StochasticProcesses.TimeSeries;
using Xunit;

namespace MathForge.Tests.StochasticProcesses;

public sealed class ModelTests
{
    [Fact]
    public void ArmaKeepsSeparateValueAndInnovationHistories()
    {
        var process = new ArmaProcess([0.5], [2, -1], 1);
        Assert.Equal(3, process.Next(2));
        Assert.Equal(6.5, process.Next(0));
        Assert.Equal(2.25, process.Next(0));
        Assert.Equal(1, new ArmaProcess([], [1]).Next(1));
        Assert.Equal(2, new ArmaProcess([1], []).Next(2));
    }

    [Fact]
    public void RenewalBatchesContinueAtPreviousArrival()
    {
        var random = new SplitMix64(1);
        var times = new double[2];
        var last = RenewalProcess.Fill(random, _ => 2, times);
        RenewalProcess.Fill(random, _ => 1, times, last);
        Assert.Equal(new double[] { 5, 6 }, times);
        Assert.Throws<ArithmeticException>(() => RenewalProcess.Fill(random, _ => 0, times));
    }

    [Fact]
    public void QueueMatchesSingleAndTwoServerSolutions()
    {
        var single = ErlangC.Calculate(2, 3);
        Assert.Equal(1, single.SystemTime, 12);
        Assert.Equal(2, single.SystemSize, 12);
        var pair = ErlangC.Calculate(1, 1, 2);
        Assert.Equal(1.0 / 3, pair.DelayProbability, 12);
        Assert.Equal(1.0 / 3, pair.QueueLength, 12);
        Assert.Throws<ArgumentOutOfRangeException>(() => ErlangC.Calculate(2, 1, 2));
    }
}
