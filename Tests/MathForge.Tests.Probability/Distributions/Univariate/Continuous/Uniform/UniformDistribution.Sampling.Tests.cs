using MathForge.Distributions.Univariate.Continuous.Uniform;
using MathForge.Random.Generators.SplitMix;
namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Uniform;

public sealed class UniformDistribution_Sampling_Tests
{
    [Fact]
    public void Sample_RepeatsSequenceAndMatchesExpectedMean_WhenSeedIsFixed()
    {
        var distribution = new UniformDistribution<double>(2d, 6d);
        var random = new SplitMix64(42);
        var replay = new SplitMix64(42);
        const int sampleCount = 4096;

        var samples = Enumerable.Range(0, sampleCount).Select(_ => distribution.Sample(random)).ToArray();
        var repeatedSamples = Enumerable.Range(0, sampleCount).Select(_ => distribution.Sample(replay)).ToArray();

        Assert.Equal(samples, repeatedSamples);
        Assert.All(samples, value => Assert.True(double.IsFinite(value)));
        Assert.All(samples, value => Assert.True(value >= 2d));
        Assert.All(samples, value => Assert.True(value <= 6d));
        var errorBound = 6d * Math.Sqrt((4d / 3d) / sampleCount);
        Assert.InRange(samples.Average(), (4) - errorBound, (4) + errorBound);
    }
}
