using MathForge.Statistics.Correlation;
using MathForge.Statistics.Descriptive;
using MathForge.Statistics.Streaming;
using Xunit;

namespace MathForge.Tests.Statistics;

public sealed class PairedTests
{
    [Fact]
    public void OnlineRegressionUsesPairedObservations()
    {
        var stats = new RunningCovariance<double>();
     
        stats.Add(1, 5);
        stats.Add(2, 8);
        stats.Add(3, 11);
      
        Assert.Equal(2, stats.PopulationCovariance);
        Assert.Equal(3, stats.SampleCovariance);
        Assert.Equal(3, stats.Slope);
        Assert.Equal(2, stats.Intercept);
        Assert.Throws<ArgumentOutOfRangeException>(() => stats.Add(4, double.NaN));
        Assert.Equal(3, stats.Count);
    }

    [Fact]
    public void RanksCorrectForTies()
    {
        double[] x = [1, 1, 2];
        double[] y = [2, 3, 1];
       
        Assert.Equal(-Math.Sqrt(0.75), RankCorrelation.Spearman(x, y), 12);
        Assert.Equal(-2 / Math.Sqrt(6), RankCorrelation.KendallTauB(x, y), 12);
        Assert.True(double.IsNaN(RankCorrelation.KendallTauB([1, 1], [1, 2])));
    }

    [Fact]
    public void WeightsMatchRepeatedObservations()
    {
        var stats = new WeightedStatistics();
       
        stats.Add(2, 1);
        stats.Add(6, 3);
        stats.Add(100, 0);
       
        Assert.Equal(5, stats.Mean);
        Assert.Equal(3, stats.PopulationVariance);
        Assert.Throws<ArgumentOutOfRangeException>(() => stats.Add(1, -1));
    }
}
