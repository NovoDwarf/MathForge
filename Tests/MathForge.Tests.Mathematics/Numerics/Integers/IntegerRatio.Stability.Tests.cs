using System.Numerics;
using MathForge.Numerics.Integers;
using Xunit;

namespace MathForge.Tests.Mathematics.Numerics.Integers;

public sealed class IntegerRatio_Stability_Tests
{
    [Fact]
    public void Logarithm_PreservesTinyDeviation_WhenRatioIsNearOne()
    {
        var denominator = BigInteger.One << 256;
        var numerator = denominator + BigInteger.One;
        var expected = Math.ScaleB(1d, -256);

        var result = IntegerRatio.Log<double>(numerator, denominator);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void Logarithm_AvoidsOverflowBeforeScaling_WhenUsingHalf()
    {
        const int exponent = 70000;
        var numerator = BigInteger.One << exponent;
        var expected = (double)(Half)(exponent * Math.Log(2d));

        var result = IntegerRatio.Log<Half>(numerator, BigInteger.One);

        Assert.True(Half.IsFinite(result));
        Assert.InRange((double)result, expected - 32d, expected + 32d);
    }
}
