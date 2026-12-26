using MathForge.Distributions.Univariate.Discrete.Rademacher;

namespace MathForge.Tests.Probability.Distributions.Univariate.Discrete.Rademacher;

public sealed class RademacherDistribution_Probability_Tests
{
    [Fact]
    public void Distribution_AssignsMassOnlyToUnitSigns_WhenEvaluatingOutcomes()
    {
        var distribution = new RademacherDistribution<int, double>(0.25);

        var lowerMass = distribution.ProbabilityMass(-1);
        var zeroMass = distribution.ProbabilityMass(0);
        var upperMass = distribution.ProbabilityMass(1);
        var lowerQuantile = distribution.Quantile(0.5);
        var upperQuantile = distribution.Quantile(0.9);

        Assert.Equal(0.75, lowerMass, 1e-12);
        Assert.Equal(0d, zeroMass);
        Assert.Equal(0.25, upperMass, 1e-12);
        Assert.Equal(-1, lowerQuantile);
        Assert.Equal(1, upperQuantile);
    }
}
