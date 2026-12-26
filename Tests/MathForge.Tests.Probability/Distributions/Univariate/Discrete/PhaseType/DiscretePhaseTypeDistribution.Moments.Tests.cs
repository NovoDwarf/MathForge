using MathForge.Distributions.Univariate.Discrete.PhaseType;

namespace MathForge.Tests.Probability.Distributions.Univariate.Discrete.PhaseType;

public sealed class DiscretePhaseTypeDistribution_Moments_Tests
{
    [Fact]
    public void Moments_MatchOnePhaseGeometricWaitingTime()
    {
        var distribution = new DiscretePhaseTypeDistribution<int, float>([1], new float[,] { { 0.5f } });

        var mean = distribution.Mean;
        var variance = distribution.Variance;
        var skewness = distribution.Skewness;
        var kurtosis = distribution.ExcessKurtosis;

        Assert.Equal(2f, mean, 0.00001f);
        Assert.Equal(2f, variance, 0.00001f);
        Assert.Equal(1.5f / MathF.Sqrt(0.5f), skewness, 0.00001f);
        Assert.Equal(6.5f, kurtosis, 0.00001f);
        Assert.Equal(3, distribution.Quantile(0.8f));
    }

    [Fact]
    public void Configuration_DoesNotExposeMutableState()
    {
        var distribution = new DiscretePhaseTypeDistribution<int, double>([1], new double[,] { { 0.5 } });

        distribution.InitialProbabilities[0] = 0;
        distribution.TransientTransitions[0, 0] = 0;

        Assert.Equal(0.5, distribution.ProbabilityMass(1));
        Assert.False(distribution.IsBounded);
    }
}
