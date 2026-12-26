using MathForge.Distributions.Univariate.Continuous.Gamma;
using MathForge.Random.Generators.SplitMix;
namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Gamma;

public sealed class GammaDistribution_Sampling_Tests
{
    [Fact]
    public void Sample_RepeatsSequenceAndMatchesExpectedMean_WhenSeedIsFixed()
    {
        var distribution = new GammaDistribution<double>(2d, 3d);
        var random = new SplitMix64(42);
        var replay = new SplitMix64(42);
        const int sampleCount = 4096;

        var samples = Enumerable.Range(0, sampleCount).Select(_ => distribution.Sample(random)).ToArray();
        var repeatedSamples = Enumerable.Range(0, sampleCount).Select(_ => distribution.Sample(replay)).ToArray();

        Assert.Equal(samples, repeatedSamples);
        Assert.All(samples, value => Assert.True(double.IsFinite(value)));
        Assert.All(samples, value => Assert.True(value >= 0d));
        var errorBound = 6d * Math.Sqrt((18d) / sampleCount);
        Assert.InRange(samples.Average(), (6) - errorBound, (6) + errorBound);
    }
}
