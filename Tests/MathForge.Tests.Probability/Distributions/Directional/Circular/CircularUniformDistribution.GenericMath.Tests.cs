using MathForge.Distributions.Directional.Circular;
using MathForge.Random.Generators.SplitMix;

namespace MathForge.Tests.Probability.Distributions.Directional.Circular;

public sealed class CircularUniformDistribution_GenericMath_Tests
{
    [Fact]
    public void Single_UsesHalfOpenSupportAndAngularEntropy()
    {
        var distribution = new CircularUniformDistribution<float>();
        var random = new SplitMix64(42);

        var sample = distribution.Sample(random);
        var entropy = distribution.DifferentialEntropy;

        Assert.True(distribution.Contains(sample));
        Assert.False(distribution.Contains(float.Tau));
        Assert.Equal(float.Log(float.Tau), entropy);
    }
}
