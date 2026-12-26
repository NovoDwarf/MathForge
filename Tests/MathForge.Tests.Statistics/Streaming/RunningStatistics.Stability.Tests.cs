using MathForge.Statistics.Streaming;
using Xunit;

namespace MathForge.Tests.Statistics.Streaming;

public sealed class RunningStatistics_Stability_Tests
{
    [Fact]
    public void Add_KeepsMeanAndStandardDeviationFiniteAtOppositeExtremes()
    {
        var statistics = new RunningStatistics<double>();

        statistics.Add(-double.MaxValue);
        statistics.Add(double.MaxValue);

        Assert.Equal(0d, statistics.Mean);
        Assert.Equal(double.PositiveInfinity, statistics.PopulationVariance);
        Assert.Equal(double.MaxValue, statistics.PopulationStandardDeviation);
    }

    [Fact]
    public void Add_DoesNotOverflowIntermediateSumForRepresentableVariance()
    {
        var statistics = new RunningStatistics<double>();
        var magnitude = 1e154;

        statistics.Add(-magnitude);
        statistics.Add(magnitude);

        Assert.Equal(0d, statistics.Mean);
        Assert.Equal(1d, statistics.PopulationVariance / 1e308, 14);
        Assert.Equal(1d, statistics.PopulationStandardDeviation / magnitude, 14);
    }

    [Fact]
    public void Add_PreservesTinyStandardDeviationWhenVarianceUnderflows()
    {
        var statistics = new RunningStatistics<double>();

        statistics.Add(-1e-300);
        statistics.Add(1e-300);

        Assert.Equal(0d, statistics.PopulationVariance);
        Assert.Equal(1d, statistics.PopulationStandardDeviation / 1e-300, 14);
    }

    [Fact]
    public void Add_AccumulatesHalfPastMaximumRepresentableCount()
    {
        var statistics = new RunningStatistics<Half>();

        for (var index = 0; index < 70_000; index++)
            statistics.Add((Half)(index % 2 == 0 ? 1 : 3));

        Assert.Equal(70_000, statistics.Count);
        Assert.Equal((Half)2, statistics.Mean);
        Assert.Equal((Half)1, statistics.PopulationVariance);
    }

    [Fact]
    public void Add_PreservesNearUlpCenteredVarianceAtLargeDoubleOffset()
    {
        var statistics = new RunningStatistics<double>();
        const double baseline = 1e16;

        statistics.Add(baseline);
        statistics.Add(baseline + 2);
        statistics.Add(baseline + 4);

        Assert.Equal(baseline + 2, statistics.Mean);
        Assert.Equal(8d / 3, statistics.PopulationVariance, 14);
        Assert.Equal(4d, statistics.SampleVariance, 14);
    }

    [Fact]
    public void Add_PreservesSinglePrecisionForLargeOffsets()
    {
        var statistics = new RunningStatistics<float>();
        const float baseline = 100_000_000;

        for (var index = 0; index < 1000; index++)
            statistics.Add(index % 2 == 0 ? baseline : baseline + 8);

        Assert.Equal(16f, statistics.PopulationVariance, 4);
        Assert.Equal(4f, statistics.PopulationStandardDeviation, 4);
    }
}
