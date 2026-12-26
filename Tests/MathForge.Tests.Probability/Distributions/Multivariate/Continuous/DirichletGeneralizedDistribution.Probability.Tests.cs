using MathForge.Distributions.Multivariate.Continuous;
using MathForge.Random.Generators.SplitMix;

namespace MathForge.Tests.Probability.Distributions.Multivariate.Continuous;

public sealed class DirichletGeneralizedDistribution_Probability_Tests
{
    [Fact]
    public void GeneralizedLaw_ReducesToOrdinaryDirichletForMatchingShapes()
    {
        var generalized = new DirichletGeneralizedDistribution<double>([2, 3], [7, 4]);
        var ordinary = new DirichletDistribution<double>([2, 3, 4]);
        double[] x = [0.2, 0.3, 0.5];

        var density = generalized.ProbabilityDensity(x);
        var sample = generalized.Sample(new SplitMix64(42));

        Assert.Equal(ordinary.ProbabilityDensity(x), density, 9);
        for (var index = 0; index < x.Length; index++)
            Assert.Equal(ordinary.Mean[index], generalized.Mean[index], 12);
        Assert.Equal(1, sample.Sum(), 12);
        Assert.All(sample, value => Assert.InRange(value, 0, 1));
    }
}
