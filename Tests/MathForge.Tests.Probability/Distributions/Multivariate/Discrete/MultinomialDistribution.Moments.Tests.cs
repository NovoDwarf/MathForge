using MathForge.Distributions.Multivariate.Discrete;

namespace MathForge.Tests.Probability.Distributions.Multivariate.Discrete;

public sealed class MultinomialDistribution_Moments_Tests
{
    [Fact]
    public void Single_CountSupportAndCovarianceRespectZeroProbabilities()
    {
        var distribution = new MultinomialDistribution<float>(4, [1, 1, 0]);

        var covariance = distribution.Covariance;

        Assert.True(distribution.Contains([1, 3, 0]));
        Assert.False(distribution.Contains([1, 2, 1]));
        Assert.Equal(1f, covariance[0, 0]);
        Assert.Equal(-1f, covariance[0, 1]);
        Assert.Equal(0f, covariance[2, 2]);
    }
}
