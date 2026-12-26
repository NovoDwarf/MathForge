using MathForge.Distributions.Multivariate.Continuous;
using MathForge.LinearAlgebra.Matrices;

namespace MathForge.Tests.Probability.Distributions.Multivariate.Continuous;

public sealed class StudentTMultivariateDistribution_Moments_Tests
{
    [Fact]
    public void FiniteMoments_DependOnDegreesOfFreedom()
    {
        var finite = new StudentTMultivariateDistribution<float>(4, [1, 2], Matrix<float>.Identity(2));
        var infinite = new StudentTMultivariateDistribution<float>(1, [1, 2], Matrix<float>.Identity(2));

        var covariance = finite.Covariance;

        Assert.True(finite.HasMean);
        Assert.Equal(2f, covariance![0, 0]);
        Assert.False(infinite.HasMean);
        Assert.False(infinite.HasCovariance);
        Assert.Null(infinite.Covariance);
    }
}
