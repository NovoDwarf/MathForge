using MathForge.Distributions.Univariate.Discrete.Binomial;
using MathForge.Random.Generators.SplitMix;
namespace MathForge.Tests.Probability.Distributions.Univariate.Discrete.Binomial;

public sealed class BernoulliDistribution_Sampling_Tests
{
    [Fact]
    public void Sample_RepeatsSequenceAndMatchesExpectedMean_WhenSeedIsFixed()
    {
        var distribution = new BernoulliDistribution<int, double>(0.25);
        var random = new SplitMix64(42);
        var replay = new SplitMix64(42);
        const int sampleCount = 4096;

        var samples = Enumerable.Range(0, sampleCount).Select(_ => distribution.Sample(random)).ToArray();
        var repeatedSamples = Enumerable.Range(0, sampleCount).Select(_ => distribution.Sample(replay)).ToArray();

        Assert.Equal(samples, repeatedSamples);
        Assert.All(samples, value => Assert.True(value >= 0));
        Assert.All(samples, value => Assert.True(value <= 1));
        var errorBound = 6d * Math.Sqrt((0.1875) / sampleCount);
        Assert.InRange(samples.Average(), (0.25) - errorBound, (0.25) + errorBound);
    }
}
