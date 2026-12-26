using System.Numerics;
using MathForge.Distributions.Univariate.Continuous.Gamma;
using MathForge.Numerics.Constants;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Gamma;

public sealed class ChiSquaredDistribution_Generic_Tests
{
    [Fact]
    public void Characteristics_Double() => CheckCharacteristics<double>();

    [Fact]
    public void Characteristics_Single() => CheckCharacteristics<float>();

    private static void CheckCharacteristics<T>() where T : IFloatingPointIeee754<T>, IMinMaxValue<T>
    {
        var distribution = new ChiSquaredDistribution<T>(Numbers<T>.Two);
        var x = Numbers<T>.Two;

        var density = distribution.ProbabilityDensity(x);
        var cumulative = distribution.CumulativeDistribution(x);
        var survival = distribution.SurvivalFunction(x);

        Assert.Equal(double.CreateChecked(T.CreateChecked(0.5 / Math.E)), double.CreateChecked(density), 5);
        Assert.Equal(double.CreateChecked(T.CreateChecked(1 - 1 / Math.E)), double.CreateChecked(cumulative), 5);
        Assert.Equal(1, double.CreateChecked(cumulative + survival), 5);
        Assert.Equal(2, double.CreateChecked(distribution.Mean), 5);
        Assert.Equal(4, double.CreateChecked(distribution.Variance), 5);
        Assert.Equal(0.5, double.CreateChecked(distribution.HazardFunction(T.PositiveInfinity)), 5);
    }
}
