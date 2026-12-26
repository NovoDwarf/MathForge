using MathForge.Statistics.Streaming;
using Xunit;

namespace MathForge.Tests.Statistics.Streaming;

public sealed class RunningStatistics_Merge_Tests
{
    [Fact]
    public void Merge_PreservesLargeVarianceAndInputGroup()
    {
        var left = new RunningStatistics<double>();
        var right = new RunningStatistics<double>();
        left.Add(-1e154);
        right.Add(1e154);

        left.Merge(right);

        Assert.Equal(2, left.Count);
        Assert.Equal(0d, left.Mean);
        Assert.Equal(1d, left.PopulationVariance / 1e308, 14);
        Assert.Equal(1, right.Count);
        Assert.Equal(1e154, right.Mean);
        Assert.Equal(0d, right.PopulationVariance);
    }

    [Fact]
    public void Merge_DoesNotLoseContributionFromMuchSmallerSample()
    {
        var left = new RunningStatistics<double>();
        var right = new RunningStatistics<double>();
        left.Add(1e20);
        right.Add(0);
        for (var index = 0; index < 60; index++)
            right.Merge(right);

        left.Merge(right);

        Assert.Equal((1L << 60) + 1, left.Count);
        Assert.Equal(1d, left.Mean / (1e20 / ((1L << 60) + 1)), 14);
    }

    [Fact]
    public void Merge_PreservesNearUlpGroupMeanResiduals()
    {
        var left = new RunningStatistics<double>();
        var right = new RunningStatistics<double>();
        const double baseline = 1e16;
        left.Add(baseline);
        left.Add(baseline + 2);
        right.Add(baseline + 4);
        right.Add(baseline + 6);

        left.Merge(right);

        Assert.Equal(5d, left.PopulationVariance, 14);
        Assert.Equal(baseline + 4, left.Mean);
    }

    [Fact]
    public void Merge_PreservesMomentWhenAccumulatedVarianceWasInfinite()
    {
        var left = new RunningStatistics<double>();
        var right = new RunningStatistics<double>();
        left.Add(-1.5e154);
        left.Add(1.5e154);
        right.Add(0);
        right.Add(0);

        left.Merge(right);

        Assert.Equal(4, left.Count);
        Assert.Equal(0d, left.Mean);
        Assert.Equal(1d, left.PopulationVariance / 1.125e308, 14);
    }

    [Fact]
    public void Merge_CopiesStateAndDoesNotMutateOnCountOverflow()
    {
        var left = new RunningStatistics<double>();
        var right = new RunningStatistics<double>();
        right.Add(4);
        for (var index = 0; index < 62; index++)
            right.Merge(right);
        left.Merge(right);

        Assert.Throws<OverflowException>(() => left.Merge(right));

        Assert.Equal(1L << 62, left.Count);
        Assert.Equal(4d, left.Mean);
        Assert.Equal(0d, left.PopulationVariance);
    }
}
