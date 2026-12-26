using MathForge.Distributions.Univariate.Discrete.FractalParabolic;

namespace MathForge.Tests.Probability.Distributions.Univariate.Discrete.FractalParabolic;

public sealed class FractalParabolicDistribution_Characteristics_Tests
{
    [Fact]
    public void Characteristics_MatchKnownMomentsAndSupport()
    {
        var law = new FractalParabolicDistribution<long, float>(3, 0, 0);

        var variance = law.Variance;

        Assert.Equal(1L, law.Minimum);
        Assert.Equal(3L, law.Maximum);
        Assert.Equal(new long[] { 1, 2, 3 }, law.Modes);
        Assert.Equal(2d, law.Mean, 1e-6);
        Assert.Equal(2d / 3d, variance, 1e-6);
        Assert.Equal(-1.5d, law.ExcessKurtosis, 1e-5);
    }
}
