using MathForge.Distributions.Univariate.Continuous.Beta;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Beta;

public sealed class BetaNoncentralDistribution_Moments_Tests
{
    [Fact]
    public void Moments_MatchCentralAndPoissonMixture()
    {
        var central = new BetaNoncentralDistribution<double>(2, 3, 0);
        var noncentral = new BetaNoncentralDistribution<double>(2, 1, 4);
        var firstMoment = 0d;
        var secondMoment = 0d;
        var weight = Math.Exp(-2);
        for (var index = 0; index < 50; index++)
        {
            firstMoment += weight * (2d + index) / (3 + index);
            secondMoment += weight * (2d + index) / (4 + index);
            weight *= 2d / (index + 1);
        }

        var mean = noncentral.Mean;
        var variance = noncentral.Variance;

        Assert.Equal(0.4, central.Mean, 12);
        Assert.Equal(0.04, central.Variance, 12);
        Assert.Equal(firstMoment, mean, 12);
        Assert.Equal(secondMoment - firstMoment * firstMoment, variance, 12);
    }

    [Fact]
    public void GenericProbability_SupportsSinglePrecision()
    {
        var distribution = new BetaNoncentralDistribution<float>(2, 1, 6);
        var expected = MathF.Pow(0.4f, 2) * MathF.Exp(3 * (0.4f - 1));

        var cumulative = distribution.CumulativeDistribution(0.4f);

        Assert.Equal(expected, cumulative, 0.00001f);
        Assert.True(distribution.Contains(0.4f));
    }
}
