using MathForge.Numerics;
using Xunit;

namespace MathForge.Tests.Mathematics.Numerics;

public sealed class NumericUtils_Comparison_Tests
{
    [Fact]
    public void Compare_AvoidsOverflow_WhenValuesAreExtremeOrUnordered()
    {
        const int min = int.MinValue;
        const int max = int.MaxValue;
        const double largest = double.MaxValue;

        var integerDifference = NumericUtils.Approximately(min, max, max);
        var integerRelative = NumericUtils.ApproximatelySmart(min, max, 0, 2);
        var floatingDifference = NumericUtils.Approximately(-largest, largest, largest);
        var floatingRelative = NumericUtils.ApproximatelySmart(-largest, largest, 0d, 1.99d);
        var nan = NumericUtils.Approximately(double.NaN, double.NaN, 0d);
        var infinity = NumericUtils.Approximately(double.PositiveInfinity, double.PositiveInfinity, 0d);

        Assert.False(integerDifference);
        Assert.True(integerRelative);
        Assert.False(floatingDifference);
        Assert.False(floatingRelative);
        Assert.False(nan);
        Assert.True(infinity);
    }
}
