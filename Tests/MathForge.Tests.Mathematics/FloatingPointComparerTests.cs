using MathForge.Utilities;
using MathForge.Utilities.Comparers;

namespace MathForge.Tests.Mathematics;

public sealed class FloatingPointComparerTests
{
    [Fact]
    public void NearlyEquals_HandlesRoundingAndBothToleranceScales()
    {
        Assert.True(FloatingPointComparer.NearlyEquals(0.1 + 0.2, 0.3));
        Assert.True(FloatingPointComparer.NearlyEquals(0.1f + 0.2f, 0.3f));
        Assert.True(FloatingPointComparer.NearlyEquals(1e-13, 0.0));
        Assert.True(FloatingPointComparer.NearlyEquals(1e12, 1e12 + 10));
        Assert.False(FloatingPointComparer.NearlyEquals(1.0, 1.001));
        Assert.False(FloatingPointComparer.NearlyEquals(0.1 + 0.2, 0.3, 0.0, 0.0));
        Assert.True(FloatingPointComparer.IsNearlyZero(-1e-13));
    }

    [Fact]
    public void NearlyEquals_HandlesSpecialValuesAndOverflow()
    {
        Assert.False(FloatingPointComparer.NearlyEquals(double.NaN, double.NaN));
        Assert.False(FloatingPointComparer.NearlyEquals(double.PositiveInfinity, 1.0));
        Assert.False(FloatingPointComparer.NearlyEquals(double.NegativeInfinity, double.PositiveInfinity));
        Assert.True(FloatingPointComparer.NearlyEquals(double.PositiveInfinity, double.PositiveInfinity));
        Assert.True(FloatingPointComparer.NearlyEquals(-0.0, 0.0));
        Assert.False(FloatingPointComparer.NearlyEquals(double.MaxValue, -double.MaxValue));
        Assert.True(FloatingPointComparer.NearlyEquals(double.MaxValue, -double.MaxValue, 0.0, 2.0));
        Assert.False(FloatingPointComparer.NearlyEquals(float.MaxValue, -float.MaxValue));
        Assert.False(FloatingPointComparer.NearlyEquals(double.Epsilon, 0.0, 0.0, 0.0));
    }

    [Theory]
    [InlineData(-1.0)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void NearlyEquals_RejectsInvalidTolerancesEvenForEqualValues(double tolerance)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => FloatingPointComparer.NearlyEquals(1.0, 1.0, tolerance));
        Assert.Throws<ArgumentOutOfRangeException>(() => FloatingPointComparer.NearlyEquals(1.0, 1.0, 0.0, tolerance));
        Assert.Throws<ArgumentOutOfRangeException>(() => FloatingPointComparer.NearlyEquals(1f, 1f, (float)tolerance));
    }

    [Fact]
    public void Ordering_TreatsNearValuesAsEqualAndNaNAsUnordered()
    {
        Assert.False(FloatingPointComparer.LessThan(1.0, 1.0 + 1e-13));
        Assert.False(FloatingPointComparer.GreaterThan(1.0, 1.0 + 1e-13));
        Assert.True(FloatingPointComparer.LessThanOrEqual(1.0, 1.0 + 1e-13));
        Assert.True(FloatingPointComparer.GreaterThanOrEqual(1.0, 1.0 + 1e-13));
        Assert.True(FloatingPointComparer.LessThan(1.0, 2.0));
        Assert.True(FloatingPointComparer.GreaterThan(double.PositiveInfinity, 2.0));
        Assert.False(FloatingPointComparer.LessThanOrEqual(double.NaN, 1.0));
        Assert.False(FloatingPointComparer.GreaterThanOrEqual(1.0, double.NaN));
        Assert.False(NumericUtils<double>.LessThanOrEqual(double.NaN, 1.0, 0.0));
        Assert.False(NumericUtils<double>.GreaterThanOrEqual(1.0, double.NaN, 0.0));
        Assert.False(DoubleUtils.Approximately(double.PositiveInfinity, 1.0));
    }

    [Fact]
    public void SinglePrecision_HandlesSpecialValuesAndOrdering()
    {
        Assert.False(FloatingPointComparer.NearlyEquals(float.NaN, float.NaN));
        Assert.False(FloatingPointComparer.NearlyEquals(float.PositiveInfinity, 1f));
        Assert.True(FloatingPointComparer.NearlyEquals(float.NegativeInfinity, float.NegativeInfinity));
        Assert.True(FloatingPointComparer.IsNearlyZero(-1e-7f));
        Assert.True(FloatingPointComparer.LessThan(1f, 2f));
        Assert.True(FloatingPointComparer.GreaterThan(2f, 1f));
        Assert.True(FloatingPointComparer.LessThanOrEqual(1f, 1f + 1e-7f));
        Assert.True(FloatingPointComparer.GreaterThanOrEqual(1f, 1f + 1e-7f));
        Assert.False(FloatingPointComparer.GreaterThanOrEqual(float.NaN, 1f));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            FloatingPointComparer.NearlyEquals(1f, 2f, 0f, float.PositiveInfinity));
    }

    [Fact]
    public void NumericUtils_PreservesIntegralAndDecimalComparisons()
    {
        Assert.False(NumericUtils<int>.Approximately(int.MinValue, int.MaxValue, 1));
        Assert.True(NumericUtils<uint>.Approximately(0, 1, 1));
        Assert.False(NumericUtils<long>.Approximately(long.MaxValue, long.MaxValue - 1, 0));
        Assert.True(NumericUtils<long>.Approximately(long.MaxValue, long.MaxValue - 1, 1));
        Assert.False(NumericUtils<int>.ApproximatelySmart(1, -100, 0, 1));
        Assert.True(NumericUtils<int>.ApproximatelySmart(int.MinValue, 0, 0, 1));
        Assert.True(NumericUtils<decimal>.ApproximatelySmart(decimal.MaxValue, -decimal.MaxValue, 0m, 2m));
        Assert.False(NumericUtils<decimal>.Approximately(decimal.MaxValue, -decimal.MaxValue, 0m));
        Assert.False(FloatingPointComparer.NearlyEquals(double.Epsilon, -double.Epsilon, 0.0, 1.5));
    }
}
