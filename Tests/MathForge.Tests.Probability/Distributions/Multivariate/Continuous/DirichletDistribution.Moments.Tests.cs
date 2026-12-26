using MathForge.Distributions.Multivariate.Continuous;

namespace MathForge.Tests.Probability.Distributions.Multivariate.Continuous;

public sealed class DirichletDistribution_Moments_Tests
{
    [Fact]
    public void Single_InteriorModeAndSupportAgreeWithSimplex()
    {
        var distribution = new DirichletDistribution<float>([2, 3, 5]);

        var mode = distribution.InteriorMode!;
        var covariance = distribution.Covariance;

        Assert.InRange(mode[0], 0.14285f, 0.14287f);
        Assert.True(distribution.Contains(mode));
        Assert.True(distribution.Contains([1, 0, 0]));
        Assert.False(distribution.Contains([0.1f, 0.2f, 0.3f]));
        Assert.InRange(covariance[0, 1], -0.00546f, -0.00544f);
    }
}
