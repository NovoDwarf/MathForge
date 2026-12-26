using MathForge.Distributions.Directional.Spherical;
using MathForge.Random.Generators.SplitMix;

namespace MathForge.Tests.Probability.Distributions.Directional.Spherical;

public sealed class BinghamDistribution_Sampling_Tests
{
    [Fact]
    public void Sample_IsUnitLengthAndConcentratedAlongPreferredAxis()
    {
        var distribution = new BinghamDistribution<double>([-4, -4, 0]);
        var random = new SplitMix64(42);

        var samples = Enumerable.Range(0, 2048).Select(_ => distribution.Sample(random)).ToArray();

        Assert.All(samples, x => Assert.Equal(1, x.Sum(value => value * value), 12));
        Assert.InRange(samples.Average(x => x[2] * x[2]), 0.6, 0.85);
        Assert.InRange(samples.Average(x => x[2]), -0.07, 0.07);
        Assert.Equal(distribution.LogKernel([0, 0, 1]), distribution.LogKernel([0, 0, -1]));
    }
}
