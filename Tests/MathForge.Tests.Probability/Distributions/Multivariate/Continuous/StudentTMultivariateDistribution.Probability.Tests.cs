using MathForge.Distributions.Multivariate.Continuous;
using MathForge.Distributions.Univariate.Continuous.StudentT;
using MathForge.LinearAlgebra.Matrices;
using MathForge.Random.Generators.SplitMix;

namespace MathForge.Tests.Probability.Distributions.Multivariate.Continuous;

public sealed class StudentTMultivariateDistribution_Probability_Tests
{
    [Fact]
    public void TwoDimensionalLaw_MatchesAnalyticDensityAtLocation()
    {
        var distribution = new StudentTMultivariateDistribution<double>(3, [0, 0], Matrix<double>.Identity(2));

        var density = distribution.ProbabilityDensity([0, 0]);
        var tail = distribution.LogProbabilityDensity([1e200, 1e200]);
        var sample = distribution.Sample(new SplitMix64(42));

        Assert.Equal(1 / Math.Tau, density, 11);
        Assert.True(double.IsFinite(tail));
        Assert.InRange(tail, -2400, -2200);
        Assert.All(sample, value => Assert.True(double.IsFinite(value)));
    }
}
