using MathForge.Distributions.Multivariate.Discrete;

namespace MathForge.Tests.Probability.Distributions.Multivariate.Discrete;

public sealed class EwensDistribution_Moments_Tests
{
    [Fact]
    public void UniformPermutation_HasReciprocalExpectedCycleCounts()
    {
        var distribution = new EwensDistribution<double>(5, 1);

        var expectedCounts = distribution.Mean;

        for (var index = 0; index < expectedCounts.Length; index++)
            Assert.Equal(1d / (index + 1), expectedCounts[index], 12);
        Assert.True(distribution.Contains([1, 0, 0, 1, 0]));
        Assert.False(distribution.Contains([1, 0, 0, 0, 0]));
    }
}
