using MathForge.Distributions.Univariate.Continuous.RaisedCosine;
using MathForge.Random.Generators.SplitMix;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.RaisedCosine;

public sealed class RaisedCosineDistribution_Sampling_Tests
{
    [Fact]
    public void Sample_ProducesSupportedRepeatableOutcomes()
    {
        var distribution = new RaisedCosineDistribution<double>(2, 2);
        var random = new SplitMix64(42);
        var replay = new SplitMix64(42);

        var samples = Enumerable.Range(0, 128).Select(_ => distribution.Sample(random)).ToArray();
        var repeated = Enumerable.Range(0, 128).Select(_ => distribution.Sample(replay)).ToArray();

        Assert.Equal(samples, repeated);
        Assert.All(samples, value => Assert.InRange(value, 0d, 4d));
        Assert.All(samples, value => Assert.True(double.IsFinite(value)));
    }
}