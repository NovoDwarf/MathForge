using MathForge.Distributions.Univariate.Discrete.Poisson;

namespace MathForge.Tests.Probability.Distributions.Univariate.Discrete.Poisson;

public sealed class ConwayMaxwellPoissonDistribution_Moments_Tests
{
    [Fact]
    public void Moments_MatchGeometricSpecialCase()
    {
        var distribution = new ConwayMaxwellPoissonDistribution<int, float>(0.5f, 0);

        var skewness = distribution.Skewness;
        var kurtosis = distribution.ExcessKurtosis;

        Assert.Equal(1.5f / MathF.Sqrt(0.5f), skewness, 0.00001f);
        Assert.Equal(6.5f, kurtosis);
        Assert.Equal(0.125f, distribution.SurvivalFunction(2), 0.00001f);
        Assert.Equal(3, distribution.Quantile(0.9f));
    }

    [Fact]
    public void GenericSeries_AgreesWithDoublePrecision()
    {
        var single = new ConwayMaxwellPoissonDistribution<int, float>(4, 2);
        var reference = new ConwayMaxwellPoissonDistribution<long, double>(4, 2);

        var mass = single.ProbabilityMass(2);

        Assert.Equal((float)reference.ProbabilityMass(2), mass, 0.00001f);
        Assert.Equal((float)reference.Mean, single.Mean, 0.00001f);
        Assert.Equal((float)reference.Variance, single.Variance, 0.00001f);
    }
}
