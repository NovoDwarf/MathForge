using MathForge.Distributions.Univariate.Continuous.Normal;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Normal;

public sealed class NormalDistribution_Probability_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticDensityAndCumulativeProbability_WhenEvaluatedInsideSupport()
    {
        var distribution = new NormalDistribution<double>(2d, 3d);

        var density = distribution.ProbabilityDensity(2d);
        var cumulative = distribution.CumulativeDistribution(2d);
        var logDensity = distribution.LogProbabilityDensity(2d);
        var logCumulative = distribution.LogCumulativeDistribution(2d);

        Assert.Equal(1d / (3d * Math.Sqrt(2d * Math.PI)), density, 1e-7);
        Assert.Equal(0.5, cumulative, 1e-7);
        Assert.Equal(Math.Log(1d / (3d * Math.Sqrt(2d * Math.PI))), logDensity, 1e-7);
        Assert.Equal(Math.Log(0.5), logCumulative, 1e-7);
    }

    [Theory]
    [InlineData(0.1)]
    [InlineData(0.5)]
    [InlineData(0.9)]
    public void Quantile_InvertsCumulativeDistribution_WhenProbabilityIsValid(double probability)
    {
        var distribution = new NormalDistribution<double>(2d, 3d);

        var quantile = distribution.Quantile(probability);
        var cumulative = distribution.CumulativeDistribution(quantile);

        Assert.Equal(probability, cumulative, 1e-7);
    }
}
