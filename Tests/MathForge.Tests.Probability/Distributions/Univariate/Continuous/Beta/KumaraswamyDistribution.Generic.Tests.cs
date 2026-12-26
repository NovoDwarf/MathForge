using System.Numerics;
using MathForge.Distributions.Univariate.Continuous.Beta;
using MathForge.Numerics.Constants;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Beta;

public sealed class KumaraswamyDistribution_Generic_Tests
{
    [Fact]
    public void Characteristics_Double() => CheckCharacteristics<double>();

    [Fact]
    public void Characteristics_Single() => CheckCharacteristics<float>();

    private static void CheckCharacteristics<T>() where T : IFloatingPointIeee754<T>
    {
        var distribution = new KumaraswamyDistribution<T>(Numbers<T>.Two, T.One);
        var x = Fractions<T>.Half;

        var density = distribution.ProbabilityDensity(x);
        var cumulative = distribution.CumulativeDistribution(x);
        var survival = distribution.SurvivalFunction(x);

        Assert.Equal(double.CreateChecked(T.One), double.CreateChecked(density), 5);
        Assert.Equal(double.CreateChecked(Fractions<T>.Quarter), double.CreateChecked(cumulative), 5);
        Assert.Equal(1, double.CreateChecked(cumulative + survival), 5);
        Assert.Equal(2d / 3d, double.CreateChecked(distribution.Mean), 5);
        Assert.Equal(1d / 18d, double.CreateChecked(distribution.Variance), 5);
    }
}
