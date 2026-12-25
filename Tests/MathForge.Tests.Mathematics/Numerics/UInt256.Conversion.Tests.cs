using System.Numerics;
using MathForge.Numerics;
using Xunit;

namespace MathForge.Tests.Mathematics.Numerics;

public sealed class UInt256_Conversion_Tests
{
    [Fact]
    public void Truncate_MatchesUnsignedBuiltIns_WhenSourceIsFloatingPoint()
    {
        var values = new[] { double.NegativeInfinity, -1d, -0.5d, double.NaN, 0.5d, 42.75d, double.PositiveInfinity, double.MaxValue };

        var truncated = values.Select(UInt256.CreateTruncating).ToArray();
        var saturated = values.Select(UInt256.CreateSaturating).ToArray();
        var decimalNegative = UInt256.CreateTruncating(-1m);
        var integerNegative = UInt256.CreateTruncating(-1);

        Assert.Equal(saturated, truncated);
        Assert.Equal(UInt256.Zero, truncated[0]);
        Assert.Equal(UInt256.Zero, truncated[1]);
        Assert.Equal(UInt256.Zero, truncated[3]);
        Assert.Equal(new UInt256(42), truncated[5]);
        Assert.Equal(UInt256.MaxValue, truncated[6]);
        Assert.Equal(UInt256.MaxValue, truncated[7]);
        Assert.Equal(UInt256.Zero, decimalNegative);
        Assert.Equal(UInt256.MaxValue, integerNegative);
    }

    [Fact]
    public void Convert_MatchesUInt128_WhenNarrowingSmallValues()
    {
        var maxLow = new UInt256(UInt128.MaxValue);
        var high = new UInt256(0, 1);
        var small = new UInt256(255);

        var max = checked((UInt128)maxLow);
        var narrowed = checked((byte)small);
        var highError = Record.Exception(() => checked((UInt128)high));
        var byteError = Record.Exception(() => checked((byte)maxLow));

        Assert.Equal(UInt128.MaxValue, max);
        Assert.Equal(byte.MaxValue, narrowed);
        Assert.IsType<OverflowException>(highError);
        Assert.IsType<OverflowException>(byteError);
    }

    [Fact]
    public void Truncate_PreservesModuloSemantics_WhenSourceIsInteger()
    {
        var huge = (BigInteger.One << 260) + 17;
        var negative = -huge;

        var positiveResult = UInt256.CreateTruncating(huge);
        var negativeResult = UInt256.CreateTruncating(negative);

        Assert.Equal(new UInt256(17), positiveResult);
        Assert.Equal(UInt256.Zero - new UInt256(17), negativeResult);
    }

    [Fact]
    public void Parse_MatchesUInt128_WhenHexOrBinaryInputEndsInNulls()
    {
        const string hexadecimal = "FF\0";
        const string binary = "1111\0";
        const System.Globalization.NumberStyles hexStyle = System.Globalization.NumberStyles.HexNumber;
        const System.Globalization.NumberStyles binaryStyle = System.Globalization.NumberStyles.BinaryNumber;

        var builtInHex = UInt128.Parse(hexadecimal, hexStyle, null);
        var builtInBinary = UInt128.Parse(binary, binaryStyle, null);
        var hex = UInt256.TryParse(hexadecimal, hexStyle, null, out var hexValue);
        var bin = UInt256.TryParse(binary, binaryStyle, null, out var binaryValue);

        Assert.True(hex);
        Assert.True(bin);
        Assert.Equal(new UInt256(builtInHex), hexValue);
        Assert.Equal(new UInt256(builtInBinary), binaryValue);
    }
}
