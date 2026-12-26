using MathForge.Distributions.Directional.Spherical;
using MathForge.Random.Generators.SplitMix;

namespace MathForge.Tests.Probability.Distributions.Directional.Spherical;

public sealed class BinghamDistribution_Support_Tests
{
    [Fact]
    public void Single_ContainsAntipodalPointsAndSample()
    {
        var distribution = new BinghamDistribution<float>([-1, -2, 0]);
        var random = new SplitMix64(7);

        var sample = distribution.Sample(random);

        Assert.True(distribution.Contains(sample));
        Assert.True(distribution.Contains([0, 0, 1]));
        Assert.True(distribution.Contains([0, 0, -1]));
        Assert.False(distribution.Contains([0, 0, 2]));
        Assert.Equal(distribution.LogKernel([0, 0, 1]), distribution.LogKernel([0, 0, -1]));
    }
}
