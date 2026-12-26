using MathForge.Distributions.Multivariate.Continuous;

namespace MathForge.Tests.Probability.Distributions.Multivariate.Continuous;

public sealed class DirichletGeneralizedDistribution_Moments_Tests
{
    [Fact]
    public void StickBreakingMoments_ReduceToOrdinaryDirichlet()
    {
        var generalized = new DirichletGeneralizedDistribution<double>([2, 3], [8, 5]);
        var ordinary = new DirichletDistribution<double>([2, 3, 5]);

        var covariance = generalized.Covariance;
        var expected = ordinary.Covariance;

        for (var row = 0; row < 3; row++)
        for (var column = 0; column < 3; column++)
            Assert.Equal(expected[row, column], covariance[row, column], 12);
    }
}
