using MathForge.Distributions.Univariate.Discrete.Poisson;

namespace MathForge.Tests.Probability.Distributions.Univariate.Discrete.Poisson;

public sealed class ConwayMaxwellPoissonDistribution_Tails_Tests
{
    [Fact]
    public void LogSurvival_BeyondNormalizationTable_RemainsRepresentable()
    {
        const int cutoff = 80;
        const double lambda = 4;
        var distribution = new ConwayMaxwellPoissonDistribution<int, double>(lambda, 2);
        var single = new ConwayMaxwellPoissonDistribution<int, float>((float)lambda, 2);

        var normalization = 1d;
        var weight = 1d;
        for (var index = 1; index <= 100; index++)
        {
            weight *= lambda / (index * (double)index);
            normalization += weight;
        }

        var firstLogWeight = 0d;
        for (var index = 1; index <= cutoff + 1; index++)
            firstLogWeight += Math.Log(lambda) - 2 * Math.Log(index);

        var relativeTail = 1d;
        var relativeTerm = 1d;
        for (var index = cutoff + 2; index <= cutoff + 100; index++)
        {
            relativeTerm *= lambda / (index * (double)index);
            relativeTail += relativeTerm;
        }

        var expected = firstLogWeight - Math.Log(normalization) + Math.Log(relativeTail);

        var actual = distribution.LogSurvivalFunction(cutoff);
        var singleActual = single.LogSurvivalFunction(cutoff);
        var logCumulative = distribution.LogCumulativeDistribution(cutoff);

        Assert.Equal(expected, actual, 1e-10);
        Assert.Equal((float)expected, singleActual, 0.001f);
        Assert.True(distribution.SurvivalFunction(cutoff) > 0);
        Assert.True(logCumulative < 0);
        Assert.Equal(expected, Math.Log(-logCumulative), 1e-10);
    }

    [Fact]
    public void LogSurvival_RejectsUnsupportedConsecutiveIntegerPrecision()
    {
        var distribution = new ConwayMaxwellPoissonDistribution<int, float>(4, 2);

        var error = Record.Exception(() => distribution.LogSurvivalFunction(16_777_216));

        Assert.IsType<ArithmeticException>(error);
    }
}
