using MathForge.Distributions.Multivariate.Continuous;
using MathForge.LinearAlgebra.Matrices;
using MathForge.Random.Generators.SplitMix;

namespace MathForge.Tests.Probability.Distributions.Multivariate.Continuous;

public sealed class StableMultivariateDistribution_Sampling_Tests
{
    [Theory]
    [InlineData(1)]
    [InlineData(1.5)]
    [InlineData(2)]
    public void SymmetricStableLaw_MatchesCharacteristicFunction(double alpha)
    {
        var distribution = new StableMultivariateDistribution(alpha, [0, 0], Matrix<double>.Identity(2));
        var random = new SplitMix64(42);

        var samples = Enumerable.Range(0, 4096).Select(_ => distribution.Sample(random)).ToArray();
        var characteristic = distribution.CharacteristicFunction([0.5, 0]);
        var expected = Math.Exp(-Math.Pow(0.5, alpha));

        Assert.Equal(expected, characteristic.Real, 12);
        Assert.InRange(samples.Average(x => Math.Cos(0.5 * x[0])), expected - 0.06, expected + 0.06);
    }
}
