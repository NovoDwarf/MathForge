using MathForge.Distributions.Univariate.Continuous.Normal;
using MathForge.Random.Generators.SplitMix;
namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Normal;

public sealed class NormalDistribution_Sampling_Tests
{
    [Fact]
    public void Sample_RepeatsSequenceAndMatchesExpectedMean_WhenSeedIsFixed()
    {
        var distribution = new NormalDistribution<double>(2d, 3d);
        var random = new SplitMix64(42);
        var replay = new SplitMix64(42);
        const int sampleCount = 4096;

        var samples = Enumerable.Range(0, sampleCount).Select(_ => distribution.Sample(random)).ToArray();
        var repeatedSamples = Enumerable.Range(0, sampleCount).Select(_ => distribution.Sample(replay)).ToArray();

        Assert.Equal(samples, repeatedSamples);
        Assert.All(samples, value => Assert.True(double.IsFinite(value)));
        
        var errorBound = 6d * Math.Sqrt((9d) / sampleCount);
        
        Assert.InRange(samples.Average(), (2) - errorBound, (2) + errorBound);
    }
}
