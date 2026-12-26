using System.Numerics;
using MathForge.Distributions.Univariate.Continuous.Bernoulli;
using MathForge.Numerics.Constants;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Bernoulli;

public sealed class ContinuousBernoulliDistribution_Generic_Tests
{
    [Fact]
    public void Characteristics_Double() => CheckCharacteristics<double>();

    [Fact]
    public void Characteristics_Single() => CheckCharacteristics<float>();

    private static void CheckCharacteristics<T>() where T : IFloatingPointIeee754<T>
    {
        var distribution = new ContinuousBernoulliDistribution<T>(Fractions<T>.Half);
        var x = Fractions<T>.Quarter;

        var density = distribution.ProbabilityDensity(x);
        var cumulative = distribution.CumulativeDistribution(x);
        var survival = distribution.SurvivalFunction(x);

        Assert.Equal(double.CreateChecked(T.One), double.CreateChecked(density), 5);
        Assert.Equal(double.CreateChecked(Fractions<T>.Quarter), double.CreateChecked(cumulative), 5);
        Assert.Equal(1, double.CreateChecked(cumulative + survival), 5);
        Assert.Equal(0.5, double.CreateChecked(distribution.Mean), 5);
        Assert.Equal(1d / 12d, double.CreateChecked(distribution.Variance), 5);
        Assert.Equal(-1.2, double.CreateChecked(distribution.ExcessKurtosis), 5);
    }
}
