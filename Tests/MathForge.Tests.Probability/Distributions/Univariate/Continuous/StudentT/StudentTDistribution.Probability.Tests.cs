using MathForge.Distributions.Univariate.Continuous.StudentT;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.StudentT;

public sealed class StudentTDistribution_Probability_Tests
{
    [Fact]
    public void Distribution_MatchesAnalyticDensityAndCumulativeProbability_WhenEvaluatedInsideSupport()
    {
        var distribution = new StudentTDistribution<double>(1d);

        var density = distribution.ProbabilityDensity(0d);
        var cumulative = distribution.CumulativeDistribution(0d);
        var logDensity = distribution.LogProbabilityDensity(0d);
        var logCumulative = distribution.LogCumulativeDistribution(0d);

        Assert.Equal(1d / Math.PI, density, 1e-7);
        Assert.Equal(0.5, cumulative, 1e-7);
        Assert.Equal(Math.Log(1d / Math.PI), logDensity, 1e-7);
        Assert.Equal(Math.Log(0.5), logCumulative, 1e-7);
    }

    [Theory]
    [InlineData(0.1)]
    [InlineData(0.5)]
    [InlineData(0.9)]
    public void Quantile_InvertsCumulativeDistribution_WhenProbabilityIsValid(double probability)
    {
        var distribution = new StudentTDistribution<double>(1d);

        var quantile = distribution.Quantile(probability);
        var cumulative = distribution.CumulativeDistribution(quantile);

        Assert.Equal(probability, cumulative, 1e-7);
    }
}
