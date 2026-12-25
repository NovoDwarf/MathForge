using MathForge.Distributions.Univariate.Continuous.Argus;

namespace MathForge.Tests.Probability.Distributions.Univariate.Continuous.Argus;

public sealed class ArgusDistribution_Probability_Tests
{
    [Fact]
    public void Distribution_ScalesDensityAndQuantile_WhenScaleChanges()
    {
        var standard = new ArgusDistribution<double>(2d, 1d);
        var scaled = new ArgusDistribution<double>(2d, 3d);

        var density = scaled.ProbabilityDensity(1.5);
        var cumulative = scaled.CumulativeDistribution(1.5);
        var quantile = scaled.Quantile(0.25);

        Assert.Equal(standard.ProbabilityDensity(0.5) / 3d, density, 1e-8);
        Assert.Equal(standard.CumulativeDistribution(0.5), cumulative, 1e-8);
        Assert.Equal(standard.Quantile(0.25) * 3d, quantile, 1e-8);
    }
}
