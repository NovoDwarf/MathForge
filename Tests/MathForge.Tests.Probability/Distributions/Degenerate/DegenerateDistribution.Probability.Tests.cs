using MathForge.Distributions.Degenerate;
using MathForge.Random.Generators.SplitMix;
namespace MathForge.Tests.Probability.Distributions.Degenerate;

public sealed class DegenerateDistribution_Probability_Tests
{
    [Fact]
    public void DegenerateDistribution_ReturnsConstantAndUnitMass_WhenEvaluatedAtConstant()
    {
        var distribution = new DegenerateDistribution<double>(3d);
        var random = new SplitMix64(23);

        var mass = distribution.ProbabilityMass(3d);
        var below = distribution.CumulativeDistribution(2d);
        var at = distribution.CumulativeDistribution(3d);
        var quantile = distribution.Quantile(0.9);
        var sample = distribution.Sample(random);

        Assert.Equal(1d, mass);
        Assert.Equal(0d, below);
        Assert.Equal(1d, at);
        Assert.Equal(3d, quantile);
        Assert.Equal(3d, sample);
    }
}
