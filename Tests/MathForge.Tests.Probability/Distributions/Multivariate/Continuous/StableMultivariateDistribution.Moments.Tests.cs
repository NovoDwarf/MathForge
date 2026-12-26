using MathForge.Distributions.Multivariate.Continuous;
using MathForge.LinearAlgebra.Matrices;

namespace MathForge.Tests.Probability.Distributions.Multivariate.Continuous;

public sealed class StableMultivariateDistribution_Moments_Tests
{
    [Fact]
    public void FiniteCovariance_ExistsOnlyForGaussianCase()
    {
        var gaussian = new StableMultivariateDistribution(2, [1, 2], Matrix<double>.Identity(2));
        var cauchy = new StableMultivariateDistribution(1, [1, 2], Matrix<double>.Identity(2));

        var covariance = gaussian.Covariance;

        Assert.Equal(2, covariance![0, 0]);
        Assert.True(gaussian.HasMean);
        Assert.False(cauchy.HasMean);
        Assert.Null(cauchy.Covariance);
    }
}
