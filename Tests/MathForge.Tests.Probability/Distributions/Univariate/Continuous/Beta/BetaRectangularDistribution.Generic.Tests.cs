using System.Numerics;
using MathForge.Distributions.Univariate.Continuous.Beta;
using MathForge.Numerics.Constants;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Beta;

public sealed class BetaRectangularDistribution_Generic_Tests
{
    [Fact]
    public void Characteristics_Double() => CheckCharacteristics<double>();

    [Fact]
    public void Characteristics_Single() => CheckCharacteristics<float>();

    private static void CheckCharacteristics<T>() where T : IFloatingPointIeee754<T>
    {
        var distribution = new BetaRectangularDistribution<T>(Numbers<T>.Two, Numbers<T>.Two, Fractions<T>.Half);
        var x = Fractions<T>.Half;

        var density = distribution.ProbabilityDensity(x);
        var cumulative = distribution.CumulativeDistribution(x);
        var survival = distribution.SurvivalFunction(x);

        Assert.Equal(double.CreateChecked(T.CreateChecked(1.25)), double.CreateChecked(density), 5);
        Assert.Equal(double.CreateChecked(Fractions<T>.Half), double.CreateChecked(cumulative), 5);
        Assert.Equal(1, double.CreateChecked(cumulative + survival), 5);
        Assert.Equal(0.5, double.CreateChecked(distribution.Mean), 5);
        Assert.Equal(1d / 15d, double.CreateChecked(distribution.Variance), 5);
    }
}
