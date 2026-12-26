using MathForge.Statistics.Descriptive;
using MathForge.Statistics.Streaming;
using Xunit;

namespace MathForge.Tests.Statistics;

public sealed class SampleTests
{
    [Fact]
    public void MergePreservesWithinAndBetweenGroupVariance()
    {
        var left = new RunningStatistics<double>();
        var right = new RunningStatistics<double>();
       
        Assert.True(double.IsNaN(left.Mean));
       
        left.Add(1e12 + 1);
       
        Assert.True(double.IsNaN(left.SampleVariance));
        
        left.Add(1e12 + 2);
        right.Add(1e12 + 3);
        left.Merge(right);
       
        Assert.Equal(3, left.Count);
        Assert.Equal(1e12 + 2, left.Mean);
        Assert.Equal(1, left.SampleVariance);
        Assert.Equal(2.0 / 3, left.PopulationVariance);
        Assert.Throws<ArgumentOutOfRangeException>(() => left.Add(double.NaN));
        Assert.Equal(3, left.Count);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(0.25, 1.75)]
    [InlineData(1, 4)]
    public void QuantileInterpolatesWithoutSortingInput(double probability, double expected)
    {
        double[] input = [4, 1, 3, 2];
     
        Assert.Equal(expected, Quantile.Calculate(input, probability));
        Assert.Equal(4, input[0]);
    }

    [Fact]
    public void QuantileRejectsUndefinedInputs()
    {
        Assert.Throws<ArgumentException>(() => Quantile.Calculate([], 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => Quantile.Calculate([1], double.NaN));
    }
}
