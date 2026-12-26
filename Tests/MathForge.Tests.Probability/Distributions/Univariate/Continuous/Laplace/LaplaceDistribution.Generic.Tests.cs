using System.Numerics;
using MathForge.Distributions.Univariate.Continuous.Laplace;
using MathForge.Numerics.Constants;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Laplace;

public sealed class LaplaceDistribution_Generic_Tests
{
    [Fact]
    public void Characteristics_Double() => CheckCharacteristics<double>();

    [Fact]
    public void Characteristics_Single() => CheckCharacteristics<float>();

    private static void CheckCharacteristics<T>() where T : IFloatingPointIeee754<T>
    {
        var distribution = new LaplaceDistribution<T>(T.Zero, T.One);
        var x = T.Zero;

        var density = distribution.ProbabilityDensity(x);
        var cumulative = distribution.CumulativeDistribution(x);
        var survival = distribution.SurvivalFunction(x);

        Assert.Equal(double.CreateChecked(Fractions<T>.Half), double.CreateChecked(density), 5);
        Assert.Equal(double.CreateChecked(Fractions<T>.Half), double.CreateChecked(cumulative), 5);
        Assert.Equal(1, double.CreateChecked(cumulative + survival), 5);
        Assert.Equal(2, double.CreateChecked(distribution.Variance), 5);
        Assert.Equal(6, double.CreateChecked(distribution.StandardizedMoment(4)), 5);
        Assert.Equal(-100 - Math.Log(2), double.CreateChecked(distribution.LogSurvivalFunction(T.CreateChecked(100))), 4);
    }
}
