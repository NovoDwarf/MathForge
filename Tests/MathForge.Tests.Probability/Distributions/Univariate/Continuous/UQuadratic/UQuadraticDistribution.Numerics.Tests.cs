using MathForge.Distributions.Univariate.Continuous.UQuadratic;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.UQuadratic;

public sealed class UQuadraticDistribution_Numerics_Tests
{
    [Fact]
    public void SinglePrecision_PreservesDistributionCharacteristics()
    {
        var distribution = new UQuadraticDistribution<float>(0, 1);
        var x = float.BitDecrement(1);
        var survival = distribution.SurvivalFunction(x);
        var q = distribution.Quantile(0.000001f);
        Assert.True(survival > 0);
        Assert.True(float.IsFinite(distribution.LogSurvivalFunction(x)));
        Assert.Equal(0.000001f, distribution.CumulativeDistribution(q), 1e-10f);
        Assert.Equal(0f, distribution.ProbabilityDensity(0.5f));
        Assert.Equal(3f, distribution.ProbabilityDensity(0f), 1e-5f);
        Assert.Equal(0.15f, distribution.Variance, 1e-6f);
    }
}
