using MathForge.Numerics.Logarithmic;
using Xunit;

namespace MathForge.Tests.Mathematics.Numerics.Logarithmic;

public sealed class LogMath_Stability_Tests
{
    [Fact]
    public void LogMath_PreservesTail_WhenAddingTermsBelowOneUlp()
    {
        const double tail = -50d;
        var expected = Math.Exp(tail);
        var values = new[] { 0d, tail };

        var added = LogMath.LogAddExp(0d, tail);
        var summed = LogMath.LogSumExp(values);

        Assert.InRange(added / expected, 1d - 1e-14, 1d + 1e-14);
        Assert.InRange(summed / expected, 1d - 1e-14, 1d + 1e-14);
    }

    [Fact]
    public void LogMath_PreservesPrecision_WhenArgumentsAreTiny()
    {
        const double argument = 1e-20;
        var expected = Math.Log(argument);

        var subtract = LogMath.LogOneMinusExp(-argument);
        var exponential = LogMath.LogExpM1(argument);
        var softplus = LogMath.Softplus(-100d);

        Assert.Equal(expected, subtract, 13);
        Assert.Equal(expected, exponential, 13);
        Assert.InRange(softplus / Math.Exp(-100d), 1d - 1e-14, 1d + 1e-14);
    }

    [Fact]
    public void LogMath_AccumulatesAccurately_WhenHalfOrSingleInputIsLong()
    {
        var halves = new Half[100000];
        var singles = new float[100000];
        var expected = Math.Log(halves.Length);

        var half = LogMath.LogSumExp(halves);
        var single = LogMath.LogSumExp(singles);

        Assert.InRange((double)half, expected - 0.01, expected + 0.01);
        Assert.InRange(single, expected - 1e-6, expected + 1e-6);
    }

    [Fact]
    public void LogMath_UsesDefinedSemantics_WhenValuesAreSpecial()
    {
        var empty = Array.Empty<double>();
        var infinity = new[] { double.NegativeInfinity, double.PositiveInfinity };
        var unordered = new[] { double.PositiveInfinity, double.NaN };

        var emptySum = LogMath.LogSumExp(empty);
        var infiniteSum = LogMath.LogSumExp(infinity);
        var nanSum = LogMath.LogSumExp(unordered);
        var zeroRatio = LogMath.LogRatio(0d, 2d);
        var infiniteDenominator = LogMath.LogRatio(1d, double.PositiveInfinity);
        var infiniteNumerator = LogMath.LogRatio(double.PositiveInfinity, 1d);
        var undefinedRatio = LogMath.LogRatio(double.PositiveInfinity, double.PositiveInfinity);
        var equalRatio = LogMath.LogRatio(2d, 2d);
        var zeroMinusExp = LogMath.LogOneMinusExp(0d);

        Assert.True(double.IsNegativeInfinity(emptySum));
        Assert.True(double.IsPositiveInfinity(infiniteSum));
        Assert.True(double.IsNaN(nanSum));
        Assert.True(double.IsNegativeInfinity(zeroRatio));
        Assert.True(double.IsNegativeInfinity(infiniteDenominator));
        Assert.True(double.IsPositiveInfinity(infiniteNumerator));
        Assert.True(double.IsNaN(undefinedRatio));
        Assert.Equal(0d, equalRatio);
        Assert.True(double.IsNegativeInfinity(zeroMinusExp));
    }

    [Fact]
    public void Scale_PreservesIdentityAndRecoversFactor_WhenScaleIsExtreme()
    {
        const double value = double.MaxValue;
        const double inverseLogScale = 1000d;
        var tiny = Math.Exp(-700d);

        var identity = LogMath.Scale(value, 0d);
        var recovered = LogMath.Scale(tiny, inverseLogScale);

        Assert.Equal(value, identity);
        Assert.InRange(recovered / Math.Exp(300d), 1d - 1e-12, 1d + 1e-12);
    }
}
