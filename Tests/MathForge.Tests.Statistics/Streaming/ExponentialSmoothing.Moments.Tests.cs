using MathForge.Statistics.Streaming;
using Xunit;

namespace MathForge.Tests.Statistics.Streaming;

public sealed class ExponentialSmoothing_Moments_Tests
{
    [Fact]
    public void Weight_HalfLifeMatchesExpectedDecay()
    {
        const double halfLife = 10;

        var weight = ExponentialSmoothing.Weight(halfLife, halfLife);

        Assert.Equal(0.5, weight, 14);
        Assert.Equal(0, ExponentialSmoothing.Weight(0, halfLife));
        Assert.Equal(0.5, ExponentialSmoothing.Weight(double.Epsilon, double.Epsilon), 14);
    }

    [Fact]
    public void Update_UsesCentralPopulationVariance()
    {
        const double mean = 2;
        const double variance = 4;
        const double sample = 6;
        const double weight = 0.5;

        var result = ExponentialSmoothing.Update(mean, variance, sample, weight);

        Assert.Equal(4, result.Mean, 14);
        Assert.Equal(6, result.Variance, 14);
    }

    [Fact]
    public void Update_PreservesEndpointsAndScalesExtremeFiniteDifferences()
    {
        var low = -double.MaxValue;
        var high = double.MaxValue;

        var ignored = ExponentialSmoothing.Update(low, 3, high, 0);
        var replaced = ExponentialSmoothing.Update(low, 3, high, 1);
        var small = ExponentialSmoothing.Update(low, 0, high, double.Epsilon);

        Assert.Equal((low, 3d), ignored);
        Assert.Equal((high, 0d), replaced);
        Assert.True(double.IsFinite(small.Mean));
        Assert.True(double.IsFinite(small.Variance));
        Assert.True(small.Variance > 0);
    }
}
