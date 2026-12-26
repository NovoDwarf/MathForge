using MathForge.Distributions.Univariate.Continuous.Argus;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Argus;

public sealed class ArgusLimitDistribution_Probability_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticDensityAndCumulativeProbability_WhenEvaluatedInsideSupport()
    {
        var distribution = new ArgusLimitDistribution<double>(1d);
        const double argument = 0.5;

        var density = distribution.ProbabilityDensity(argument);
        var cumulative = distribution.CumulativeDistribution(argument);

        Assert.Equal(3d * argument * Math.Sqrt(1d - argument * argument), density, 1e-8);
        Assert.Equal(1d - Math.Pow(1d - argument * argument, 1.5), cumulative, 1e-8);
    }

    [Theory]
    [InlineData(0.1)]
    [InlineData(0.5)]
    [InlineData(0.9)]
    public void Quantile_InvertsCumulativeDistribution_WhenProbabilityIsValid(double probability)
    {
        var distribution = new ArgusLimitDistribution<double>(1d);

        var quantile = distribution.Quantile(probability);

        Assert.Equal(probability, distribution.CumulativeDistribution(quantile), 1e-8);
    }
}
