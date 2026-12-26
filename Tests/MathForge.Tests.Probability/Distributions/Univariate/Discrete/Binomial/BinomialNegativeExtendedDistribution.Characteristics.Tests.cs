using MathForge.Distributions.Univariate.Discrete.Binomial;

namespace MathForge.Tests.Probability.Distributions.Univariate.Discrete.Binomial;

public sealed class BinomialNegativeExtendedDistribution_Characteristics_Tests
{
    [Fact]
    public void Characteristics_MatchKnownMomentsAndSupport()
    {
        var law = new BinomialNegativeExtendedDistribution<long, double>(1, -0.5, 0);

        var survival = law.SurvivalFunction(1);
        var hazard = law.HazardFunction(1);

        Assert.Equal(1L, law.Minimum);
        Assert.Equal(1L, law.Mode);
        Assert.Equal(0.5d, survival, 1e-12);
        Assert.Equal(0.5d, hazard, 1e-12);
        Assert.Equal(1d, law.CumulativeDistribution(2) + law.SurvivalFunction(2), 1e-12);
        Assert.False(law.Contains(0));
    }
}
