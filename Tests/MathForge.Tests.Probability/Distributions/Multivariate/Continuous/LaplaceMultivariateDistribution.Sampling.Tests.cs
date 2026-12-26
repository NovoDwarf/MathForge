using MathForge.Distributions.Multivariate.Continuous;
using MathForge.Random.Generators.SplitMix;

namespace MathForge.Tests.Probability.Distributions.Multivariate.Continuous;

public sealed class LaplaceMultivariateDistribution_Sampling_Tests
{
    [Fact]
    public void SymmetricExponentialMixture_MatchesCharacteristicFunction()
    {
        var distribution = new LaplaceMultivariateDistribution();
        var random = new SplitMix64(42);

        var samples = Enumerable.Range(0, 4096).Select(_ => distribution.Sample(random)).ToArray();
        var characteristic = distribution.CharacteristicFunction([1, 0]);

        Assert.Equal(2d / 3, characteristic.Real, 12);
        Assert.Equal(0, characteristic.Imaginary, 12);
        Assert.InRange(samples.Average(x => Math.Cos(x[0])), 0.60, 0.73);
        Assert.InRange(samples.Average(x => x[0] * x[0]), 0.8, 1.2);
    }
}
