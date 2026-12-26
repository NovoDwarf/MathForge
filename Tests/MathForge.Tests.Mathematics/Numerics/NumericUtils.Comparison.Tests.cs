using MathForge.Numerics;
using Xunit;

namespace MathForge.Tests.Mathematics.Numerics;

public sealed class NumericUtils_Comparison_Tests
{
    [Fact]
    public void StrictComparisonsDistinguishAdjacentValuesAndLeaveNaNUnordered()
    {
        var next = float.BitIncrement(1f);
        
        Assert.True(NumericUtils.LessThan(1f, next));
        Assert.True(NumericUtils.GreaterThan(next, 1f));
        Assert.False(NumericUtils.AreEqual(1f, next));
        Assert.True(NumericUtils.Approximately(1f, next, next - 1f));
        Assert.True(NumericUtils.AreEqual(-0d, 0d));
        Assert.True(NumericUtils.AreEqual(double.PositiveInfinity, double.PositiveInfinity));
        Assert.False(NumericUtils.AreEqual(double.NaN, double.NaN));
        Assert.False(NumericUtils.LessThanOrEqual(double.NaN, 0d));
        Assert.False(NumericUtils.GreaterThanOrEqual(0d, double.NaN));
    }

    [Fact]
    public void ZeroTolerancePreservesIeeeOrdering()
    {
        var next = double.BitIncrement(1d);
        
        Assert.True(NumericUtils.LessThan(1d, next, 0d));
        Assert.False(NumericUtils.GreaterThanOrEqual(1d, next, 0d));
        Assert.True(NumericUtils.Approximately(-0d, 0d, 0d));
        Assert.False(NumericUtils.LessThanOrEqual(double.NaN, 0d, 0d));
        Assert.True(NumericUtils.LessThan(int.MinValue, int.MaxValue, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => NumericUtils.Approximately(1d, 1d, -1d));
    }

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
