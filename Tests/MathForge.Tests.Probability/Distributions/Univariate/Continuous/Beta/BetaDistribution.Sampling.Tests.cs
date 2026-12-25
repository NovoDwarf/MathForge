using MathForge.Distributions.Univariate.Continuous.Beta;
using MathForge.Random.Generators.SplitMix;
namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Beta;

public sealed class BetaDistribution_Sampling_Tests
{
    [Fact]
    public void Sample_RepeatsSequenceAndMatchesExpectedMean_WhenSeedIsFixed()
    {
        var distribution = new BetaDistribution<double>(2d, 2d);
        var random = new SplitMix64(42);
        var replay = new SplitMix64(42);
        const int sampleCount = 4096;

        var samples = Enumerable.Range(0, sampleCount).Select(_ => distribution.Sample(random)).ToArray();
        var repeatedSamples = Enumerable.Range(0, sampleCount).Select(_ => distribution.Sample(replay)).ToArray();

        Assert.Equal(samples, repeatedSamples);
        Assert.All(samples, value => Assert.True(double.IsFinite(value)));
        Assert.All(samples, value => Assert.True(value >= 0d));
        Assert.All(samples, value => Assert.True(value <= 1d));
        var errorBound = 6d * Math.Sqrt((0.05) / sampleCount);
        Assert.InRange(samples.Average(), (0.5) - errorBound, (0.5) + errorBound);
    }
}
