using MathForge.Distributions.Directional.Circular;
using MathForge.Random.Generators.SplitMix;

namespace MathForge.Tests.Probability.Distributions.Directional.Circular;

public sealed class CircularUniformDistribution_Probability_Tests
{
    [Fact]
    public void Distribution_UsesCanonicalTurn()
    {
        var distribution = new CircularUniformDistribution<double>();

        var sample = distribution.Sample(new SplitMix64(42));
        var density = distribution.ProbabilityDensity(Math.PI);
        var median = distribution.Quantile(0.5);

        Assert.Equal(1 / Math.Tau, density, 12);
        Assert.Equal(Math.PI, median, 12);
        Assert.Equal(0.5, distribution.CumulativeDistribution(median), 12);
        Assert.Equal(0, distribution.ProbabilityDensity(Math.Tau));
        Assert.InRange(sample, 0, Math.BitDecrement(Math.Tau));
    }
}
