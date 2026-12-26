using MathForge.Distributions.Univariate.Continuous.PowerFunction;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.PowerFunction;

public sealed class PowerFunctionDistribution_Numerics_Tests
{
    [Fact]
    public void SinglePrecision_PreservesDistributionCharacteristics()
    {
        var distribution = new PowerFunctionDistribution<float>(float.MaxValue);
        var skewness = distribution.Skewness;
        var kurtosis = distribution.ExcessKurtosis;
        var q = distribution.Quantile(0.9f);
        Assert.Equal(-2f, skewness, 1e-5f);
        Assert.Equal(6f, kurtosis, 1e-5f);
        Assert.Equal(1f, q);
        Assert.Equal(0f, distribution.Quantile(0));
    }
}
