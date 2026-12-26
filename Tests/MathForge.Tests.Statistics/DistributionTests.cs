using MathForge.Statistics.Inference;
using MathForge.Statistics.Outliers;
using Xunit;

namespace MathForge.Tests.Statistics;

public sealed class DistributionTests
{
    [Fact]
    public void AnovaMatchesFWithTwoAndThreeDegreesOfFreedom()
    {
        var result = OneWayAnova.Test([0, 2], [2, 4], [4, 6]);
      
        Assert.Equal(4, result.F, 12);
        Assert.Equal(Math.Pow(3.0 / 11, 1.5), result.PValue, 10);
    }

    [Fact]
    public void RankTestsAccountForTiesAndZeroDifferences()
    {
        var test = RankTests.MannWhitney([1, 2], [2, 3]);
       
        Assert.Equal(0.5, test.U);
        Assert.Equal(0.414216178242525, test.PValue, 10);
        Assert.Equal(1.5, RankTests.Wilcoxon([1, 2, 4], [0, 3, 4]).WPlus);
        Assert.Equal(1, RankTests.Wilcoxon([1], [1]).PValue);
    }

    [Fact]
    public void ExactTailCountsBothOrderings()
    {
        var result = KolmogorovSmirnov.TwoSample([1, 2], [3, 4]);
        
        Assert.Equal(1, result.D);
        Assert.Equal(1.0 / 3, result.PValue, 14);
        Assert.Throws<ArgumentException>(() => KolmogorovSmirnov.TwoSample([1], [1]));
    }

    [Fact]
    public void OutlierIndicesReferToOriginalOrder()
    {
        Assert.Equal(new[] { 1 }, TukeyFences.Detect([2, 90, 1, 3, 4]));
    }
}
