using MathForge.Distributions.Univariate.Discrete.Binomial;
using MathForge.Random.Generators.SplitMix;

namespace MathForge.Tests.Probability.Distributions.Univariate.Discrete.Binomial;

public sealed class BinomialNegativeExtendedDistribution_Sampling_Tests
{
    [Fact]
    public void Sample_ProducesSupportedRepeatableOutcomes()
    {
        var distribution = new BinomialNegativeExtendedDistribution<int, double>(1, -0.5, 0.5);
        var random = new SplitMix64(42);
        var replay = new SplitMix64(42);

        var samples = Enumerable.Range(0, 128).Select(_ => distribution.Sample(random)).ToArray();
        var repeated = Enumerable.Range(0, 128).Select(_ => distribution.Sample(replay)).ToArray();

        Assert.Equal(samples, repeated);
        Assert.All(samples, value => Assert.InRange(value, 1, int.MaxValue));

    }
}