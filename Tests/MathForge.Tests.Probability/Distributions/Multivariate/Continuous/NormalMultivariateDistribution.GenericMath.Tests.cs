using MathForge.Distributions.Multivariate.Continuous;
using MathForge.LinearAlgebra.Matrices;

namespace MathForge.Tests.Probability.Distributions.Multivariate.Continuous;

public sealed class NormalMultivariateDistribution_GenericMath_Tests
{
    [Fact]
    public void Single_UsesFiniteVectorSupportAndUnivariateMarginalDensity()
    {
        var distribution = new NormalMultivariateDistribution<float>([2], Matrix<float>.Identity(1));

        var density = distribution.ProbabilityDensity([2]);
        var mode = distribution.Mode;

        Assert.InRange(density, 0.39894f, 0.39895f);
        Assert.Equal(new[] { 2f }, mode);
        Assert.True(distribution.Contains([2]));
        Assert.False(distribution.Contains([float.NaN]));
        Assert.False(distribution.Contains([2, 3]));
    }
}
