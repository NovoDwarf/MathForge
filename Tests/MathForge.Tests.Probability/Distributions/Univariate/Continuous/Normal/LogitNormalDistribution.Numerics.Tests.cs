using MathForge.Distributions.Univariate.Continuous.Normal;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Normal;

public sealed class LogitNormalDistribution_Numerics_Tests
{
    [Fact]
    public void SinglePrecision_PreservesDistributionCharacteristics()
    {
        var distribution = new LogitNormalDistribution<float>(0, 1);
        var x = float.BitDecrement(1);
        var logSurvival = distribution.LogSurvivalFunction(x);
        var q = distribution.Quantile(0.9f);
        Assert.True(float.IsFinite(logSurvival));
        Assert.Equal(0.9f, distribution.CumulativeDistribution(q), 1e-5f);
        Assert.Equal(0.5f, distribution.Median);
        Assert.Equal(0f, distribution.Quantile(0));
        Assert.Equal(1f, distribution.Quantile(1));
    }
}
