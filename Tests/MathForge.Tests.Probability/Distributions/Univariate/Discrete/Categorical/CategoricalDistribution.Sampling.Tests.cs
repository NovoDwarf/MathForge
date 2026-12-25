using MathForge.Distributions.Univariate.Discrete.Categorical;
using MathForge.Random.Generators.SplitMix;
namespace MathForge.Tests.Probability.Distributions.Univariate.Discrete.Categorical;

public sealed class CategoricalDistribution_Sampling_Tests
{
    [Fact]
    public void Sample_RepeatsSequenceAndMatchesExpectedMean_WhenSeedIsFixed()
    {
        var distribution = new CategoricalDistribution<int, double>([1, 2, 1]);
        var random = new SplitMix64(42);
        var replay = new SplitMix64(42);
        const int sampleCount = 4096;

        var samples = Enumerable.Range(0, sampleCount).Select(_ => distribution.Sample(random)).ToArray();
        var repeatedSamples = Enumerable.Range(0, sampleCount).Select(_ => distribution.Sample(replay)).ToArray();

        Assert.Equal(samples, repeatedSamples);
        Assert.All(samples, value => Assert.True(value >= 0));
        Assert.All(samples, value => Assert.True(value <= 2));
        var errorBound = 6d * Math.Sqrt((0.5) / sampleCount);
        Assert.InRange(samples.Average(), (1) - errorBound, (1) + errorBound);
    }
}
