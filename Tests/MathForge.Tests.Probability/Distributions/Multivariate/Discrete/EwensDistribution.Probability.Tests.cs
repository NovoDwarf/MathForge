using MathForge.Distributions.Multivariate.Discrete;
using MathForge.Random.Generators.SplitMix;

namespace MathForge.Tests.Probability.Distributions.Multivariate.Discrete;

public sealed class EwensDistribution_Probability_Tests
{
    [Fact]
    public void ThreeItemsAtUnitConcentration_MatchUniformPermutationCycles()
    {
        var distribution = new EwensDistribution<double>(3, 1);
        var random = new SplitMix64(42);

        var singletonMass = distribution.ProbabilityMass([3, 0, 0]);
        var pairMass = distribution.ProbabilityMass([1, 1, 0]);
        var tripleMass = distribution.ProbabilityMass([0, 0, 1]);
        var samples = Enumerable.Range(0, 2048).Select(_ => distribution.Sample(random)).ToArray();

        Assert.Equal(1d / 6, singletonMass, 12);
        Assert.Equal(0.5, pairMass, 12);
        Assert.Equal(1d / 3, tripleMass, 12);
        Assert.All(samples, counts => Assert.Equal(3, counts[0] + 2 * counts[1] + 3 * counts[2]));
        Assert.InRange(samples.Count(counts => counts[2] == 1) / 2048d, 0.28, 0.39);
    }
}
