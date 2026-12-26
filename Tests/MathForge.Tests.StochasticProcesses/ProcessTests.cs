using MathForge.Random.Generators.SplitMix;
using MathForge.StochasticProcesses;
using MathForge.StochasticProcesses.CountingProcesses;
using MathForge.StochasticProcesses.Diffusion;
using Xunit;

namespace MathForge.Tests.StochasticProcesses;

public sealed class ProcessTests
{
    [Fact]
    public void PropagatesProbabilityInStateOrder()
    {
        var matrix = new TransitionMatrix<double>(new double[,] { { 0.4, 0.4 }, { 0, 1 } }, 0.21);
        var chain = new DiscreteMarkovChain<int, double>([10, 20], matrix);
        Assert.Equal(new double[] { 1, 0 }, chain.DistributionAfter(10, 0));
        Assert.Equal(new double[] { 0.25, 0.75 }, chain.DistributionAfter(10, 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => chain.DistributionAfter(10, -1));
    }

    [Fact]
    public void DeterministicStepsPreserveRandomStream()
    {
        var random = new SplitMix64(42);
        Assert.Equal(0, PoissonProcess.Increment(random, 5.0, 0.0));
        Assert.Equal(3, DiffusionStep.Wiener(random, 3.0, 0.0));
        Assert.Equal(2 * Math.Exp(0.5), DiffusionStep.GeometricBrownianMotion(random, 2.0, 1, 0.5, 0));
        Assert.Equal(1 + Math.Exp(-2), DiffusionStep.OrnsteinUhlenbeck(random, 2.0, 1, 1, 2, 0), 12);
        Assert.Equal(new SplitMix64(42).NextUInt64(), random.NextUInt64());
    }

    [Fact]
    public void ZeroReversionMatchesWienerWithSameSeed()
    {
        var first = new SplitMix64(123);
        var second = new SplitMix64(123);
        Assert.Equal(DiffusionStep.Wiener(first, 1.0, 0.5),
            DiffusionStep.OrnsteinUhlenbeck(second, 1.0, 0.5, 5, 0, 1));
        Assert.Equal(PoissonProcess.Increment(first, 3.0, 4), PoissonProcess.Increment(second, 6.0, 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => DiffusionStep.Wiener(first, 0.0, -1));
    }
}
