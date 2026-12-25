using MathForge.Sampling.Tables;
using MathForge.Random.Generators.SplitMix;
namespace MathForge.Tests.Probability.Sampling.Tables;

public sealed class AliasTable_Sampling_Tests
{
    [Fact]
    public void Sample_RespectsZeroWeightAndExpectedFrequencies_WhenSeedIsFixed()
    {
        var table = new AliasTable<double>([0d, 1d, 3d]);
        var random = new SplitMix64(42);
        var replay = new SplitMix64(42);
        const int sampleCount = 4096;

        var samples = Enumerable.Range(0, sampleCount).Select(_ => table.Sample(random)).ToArray();
        var repeatedSamples = Enumerable.Range(0, sampleCount).Select(_ => table.Sample(replay)).ToArray();
        var proportion = samples.Count(value => value == 1) / (double)sampleCount;

        Assert.Equal(samples, repeatedSamples);
        Assert.All(samples, value => Assert.InRange(value, 1, 2));
        Assert.InRange(proportion, 0.20, 0.30);
    }
}
