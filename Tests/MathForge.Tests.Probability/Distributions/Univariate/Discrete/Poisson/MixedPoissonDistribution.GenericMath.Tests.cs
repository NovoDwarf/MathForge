using MathForge.Distributions.Univariate.Discrete.Poisson;

namespace MathForge.Tests.Probability.Distributions.Univariate.Discrete.Poisson;

public sealed class MixedPoissonDistribution_GenericMath_Tests
{
    [Fact]
    public void LongSingle_DegenerateRateSupportsOnlyZero()
    {
        var distribution = new MixedPoissonDistribution<long, float>([0], [1]);

        var quantile = distribution.Quantile(1);

        Assert.Equal(0L, quantile);
        Assert.Equal(1f, distribution.ProbabilityMass(0));
        Assert.True(distribution.Contains(0));
        Assert.False(distribution.Contains(1));
    }
}
