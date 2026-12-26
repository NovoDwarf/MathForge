using MathForge.Distributions.Univariate.Continuous.RaisedCosine;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.RaisedCosine;

public sealed class RaisedCosineDistribution_Numerics_Tests
{
    [Fact]
    public void SinglePrecision_PreservesDistributionCharacteristics()
    {
        var distribution = new RaisedCosineDistribution<float>(0, 1);
        var x = float.BitDecrement(1);
        var survival = distribution.SurvivalFunction(x);
        var logSurvival = distribution.LogSurvivalFunction(x);
        var q = distribution.Quantile(0.9f);
        Assert.True(survival > 0);
        Assert.True(float.IsFinite(logSurvival));
        Assert.Equal(0.9f, distribution.CumulativeDistribution(q), 1e-5f);
        Assert.Equal(1f, distribution.ProbabilityDensity(0), 1e-6f);
        Assert.Equal(1f / 3 - 2f / (MathF.PI * MathF.PI), distribution.Variance, 1e-6f);
        Assert.Equal(0f, distribution.Mode);
        Assert.True(distribution.IsSymmetric);
    }
}
