using MathForge.Distributions.Univariate.Discrete.Poisson;

namespace MathForge.Tests.Probability.Distributions.Univariate.Discrete.Poisson;

public sealed class DelaporteDistribution_Characteristics_Tests
{
    [Fact]
    public void Characteristics_MatchKnownMomentsAndSupport()
    {
        var law = new DelaporteDistribution<long, double>(1, 1, 0.5);

        var survival = law.SurvivalFunction(3);

        Assert.Equal(0L, law.Minimum);
        Assert.Equal(2d, law.Mean);
        Assert.Equal(3d, law.Variance);
        Assert.Equal(3d, law.ExcessKurtosis, 1e-12);
        Assert.Equal(1d, survival + law.CumulativeDistribution(3), 1e-10);
        Assert.Equal(1d, law.ProbabilityGeneratingFunction(1d), 1e-12);
    }
}
