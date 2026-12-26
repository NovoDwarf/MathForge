using MathForge.Distributions.Univariate.Discrete.Borel;

namespace MathForge.Tests.Probability.Distributions.Univariate.Discrete.Borel;

public sealed class BorelDistribution_Characteristics_Tests
{
    [Fact]
    public void Characteristics_MatchKnownMomentsAndSupport()
    {
        var law = new BorelDistribution<long, float>(0.5f);

        var variance = law.Variance;
        var skewness = law.Skewness;

        Assert.Equal(1L, law.Minimum);
        Assert.Equal(1L, law.Mode);
        Assert.Equal(2f, law.Mean);
        Assert.Equal(4f, variance);
        Assert.Equal(4f, skewness);
        Assert.Equal(26f, law.ExcessKurtosis);
        Assert.Equal(float.PositiveInfinity, new BorelDistribution<long, float>(1f).Mean);
    }
}
