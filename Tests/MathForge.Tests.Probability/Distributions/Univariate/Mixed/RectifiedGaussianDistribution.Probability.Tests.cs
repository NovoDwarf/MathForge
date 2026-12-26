using MathForge.Distributions.Univariate.Mixed;
using MathForge.Random.Generators.SplitMix;

namespace MathForge.Tests.Probability.Distributions.Univariate.Mixed;

public sealed class RectifiedGaussianDistribution_Probability_Tests
{
    [Fact]
    public void StandardRectifiedNormal_SeparatesPointMassAndContinuousDensity()
    {
        var distribution = new RectifiedGaussianDistribution<double>();
        var random = new SplitMix64(42);

        var zero = distribution.ProbabilityMass(0);
        var density = distribution.ContinuousDensity(1);
        var sample = Enumerable.Range(0, 2048).Select(_ => distribution.Sample(random)).ToArray();

        Assert.Equal(0.5, zero, 12);
        Assert.Equal(0.5, distribution.CumulativeDistribution(0), 12);
        Assert.Equal(Math.Exp(-0.5) / Math.Sqrt(Math.Tau), density, 12);
        Assert.Equal(0, distribution.Quantile(0.4));
        Assert.All(sample, value => Assert.True(value >= 0));
        Assert.InRange(sample.Count(value => value == 0) / 2048d, 0.44, 0.56);
    }
}
