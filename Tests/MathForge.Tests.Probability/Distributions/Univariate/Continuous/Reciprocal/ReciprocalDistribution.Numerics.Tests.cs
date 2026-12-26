using MathForge.Distributions.Univariate.Continuous.Reciprocal;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Reciprocal;

public sealed class ReciprocalDistribution_Numerics_Tests
{
    [Fact]
    public void SinglePrecision_PreservesDistributionCharacteristics()
    {
        var distribution = new ReciprocalDistribution<float>(1f, 100f);
        var x = float.BitDecrement(100f);
        var survival = distribution.SurvivalFunction(x);
        var q = distribution.Quantile(0.5f);
        Assert.True(survival > 0);
        Assert.True(float.IsFinite(distribution.LogSurvivalFunction(x)));
        Assert.Equal(10f, q, 1e-5f);
        Assert.Equal(99f / MathF.Log(100f), distribution.RawMoment(1), 1e-4f);
        Assert.Equal(1f, distribution.Mode);
    }
}
