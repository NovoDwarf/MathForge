using MathForge.Distributions.Multivariate.Continuous;
using MathForge.LinearAlgebra.Matrices;
using MathForge.Random.Generators.SplitMix;

namespace MathForge.Tests.Probability.Distributions.Multivariate.Continuous;

public sealed class NormalMultivariateDistribution_Probability_Tests
{
    [Fact]
    public void CorrelatedDensity_MatchesAnalyticValue()
    {
        var covariance = new Matrix<double>(2, 2, [4, 1, 1, 1]);
        var distribution = new NormalMultivariateDistribution<double>([2, -1], covariance);
        covariance[0, 0] = 500;

        var densityAtMean = distribution.ProbabilityDensity([2, -1]);
        var logDensity = distribution.LogProbabilityDensity([3, -1]);

        Assert.Equal(1 / (Math.Tau * Math.Sqrt(3)), densityAtMean, 12);
        Assert.Equal(Math.Log(densityAtMean) - 1d / 6, logDensity, 12);
        Assert.Equal(4, distribution.Covariance[0, 0]);
    }

    [Fact]
    public void Samples_HaveSpecifiedCovariance()
    {
        var distribution = new NormalMultivariateDistribution<double>([1, 2], new Matrix<double>(2, 2, [4, 1, 1, 1]));
        var random = new SplitMix64(42);

        var samples = Enumerable.Range(0, 4096).Select(_ => distribution.Sample(random)).ToArray();

        Assert.InRange(samples.Average(x => x[0]), 0.8, 1.2);
        Assert.InRange(samples.Average(x => x[1]), 1.9, 2.1);
        Assert.InRange(samples.Average(x => (x[0] - 1) * (x[1] - 2)), 0.75, 1.25);
    }
}
