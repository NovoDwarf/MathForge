using MathForge.Distributions.Univariate.Discrete.Binomial;
using MathForge.Random.Generators.SplitMix;
namespace MathForge.Tests.Probability.Distributions.Univariate.Discrete.Binomial;

public sealed class BinomialDistribution_Sampling_Tests
{
    [Fact]
    public void Sample_RepeatsSequenceAndMatchesExpectedMean_WhenSeedIsFixed()
    {
        var distribution = new BinomialDistribution<int, double>(4, 0.5);
        var random = new SplitMix64(42);
        var replay = new SplitMix64(42);
        const int sampleCount = 4096;

        var samples = Enumerable.Range(0, sampleCount).Select(_ => distribution.Sample(random)).ToArray();
        var repeatedSamples = Enumerable.Range(0, sampleCount).Select(_ => distribution.Sample(replay)).ToArray();

        Assert.Equal(samples, repeatedSamples);
        Assert.All(samples, value => Assert.True(value >= 0));
        Assert.All(samples, value => Assert.True(value <= 4));
        var errorBound = 6d * Math.Sqrt((1d) / sampleCount);
        Assert.InRange(samples.Average(), (2) - errorBound, (2) + errorBound);
    }
}
