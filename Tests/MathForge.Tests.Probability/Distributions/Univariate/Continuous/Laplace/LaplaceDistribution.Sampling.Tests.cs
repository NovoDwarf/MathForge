using MathForge.Distributions.Univariate.Continuous.Laplace;
using MathForge.Random.Generators.SplitMix;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Laplace;

public sealed class LaplaceDistribution_Sampling_Tests
{
    [Fact]
    public void Sample_ProducesSupportedRepeatableOutcomes()
    {
        var distribution = new LaplaceDistribution<double>(2, 3);
        var random = new SplitMix64(42);
        var replay = new SplitMix64(42);

        var samples = Enumerable.Range(0, 128).Select(_ => distribution.Sample(random)).ToArray();
        var repeated = Enumerable.Range(0, 128).Select(_ => distribution.Sample(replay)).ToArray();

        Assert.Equal(samples, repeated);
        Assert.All(samples, value => Assert.InRange(value, double.NegativeInfinity, double.PositiveInfinity));
        Assert.All(samples, value => Assert.True(double.IsFinite(value)));
    }
}