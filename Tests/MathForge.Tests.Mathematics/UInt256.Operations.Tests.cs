using System.Globalization;
using System.Numerics;
using MathForge.Numerics;
using Xunit;

namespace MathForge.Tests.Mathematics;

public class UInt256_Operations_Tests
{
    [Fact]
    public void UInt256_WrapsAndCarries_WhenCrossingHalfAndFullWidth()
    {
        var low = new UInt256(UInt128.MaxValue);
        var high = new UInt256(0, 1);

        var carry = low + UInt256.One;
        var borrow = high - UInt256.One;
        var wrappedSum = UInt256.MaxValue + UInt256.One;
        var wrappedDifference = UInt256.Zero - UInt256.One;

        Assert.Equal(high, carry);
        Assert.Equal(low, borrow);
        Assert.Equal(UInt256.Zero, wrappedSum);
        Assert.Equal(UInt256.MaxValue, wrappedDifference);
    }

    [Fact]
    public void CheckedArithmetic_ThrowsOverflowException_WhenCrossingFullWidth()
    {
        var maximum = UInt256.MaxValue;
        var minimum = UInt256.Zero;

        var addition = Record.Exception(() => checked(maximum + UInt256.One));
        var subtraction = Record.Exception(() => checked(minimum - UInt256.One));

        Assert.IsType<OverflowException>(addition);
        Assert.IsType<OverflowException>(subtraction);
    }

    [Fact]
    public void Divide_ThrowsDivideByZeroException_WhenDivisorIsZero()
    {
        var divisor = UInt256.Zero;

        var error = Record.Exception(() => UInt256.One / divisor);

        Assert.IsType<DivideByZeroException>(error);
    }

    [Fact]
    public void UInt256_MatchesBigInteger_WhenPerformingArithmetic()
    {
        var random = new System.Random(23456);
        var mask = (BigInteger.One << 256) - 1;
        Span<byte> bytes = stackalloc byte[32];

        for (var index = 0; index < 512; index++)
        {
            random.NextBytes(bytes);
            var left = new BigInteger(bytes, true);
           
            random.NextBytes(bytes);
            var right = new BigInteger(bytes, true);
            
            if (index % 2 == 0)
                right = random.NextInt64(1, long.MaxValue);

            var first = (UInt256)left;
            var second = (UInt256)right;

            Assert.Equal((left + right) & mask, first + second);
            Assert.Equal((left - right) & mask, first - second);
            Assert.Equal((left * right) & mask, first * second);
            Assert.Equal(left / right, first / second);
            Assert.Equal(left % right, first % second);
            Assert.Equal(left.CompareTo(right), Math.Sign(first.CompareTo(second)));

            var shift = index & 255;
            Assert.Equal((left << shift) & mask, first << shift);
            Assert.Equal(left >> shift, first >> shift);
        }
    }

    [Fact]
    public void UInt256_RespectsConversionMode_WhenUsingGenericNumericInterfaces()
    {
        var maximum = UInt256.MaxValue;
        var zero = UInt256.Zero;

        var widened = ConvertChecked<int, UInt256>(1);
        var narrowed = ConvertChecked<UInt256, int>(42U);
        var negativeError = Record.Exception(() => ConvertChecked<int, UInt256>(-1));
        var overflowError = Record.Exception(() => ConvertChecked<UInt256, int>(maximum));
        var saturated = ConvertSaturating<int, UInt256>(-1);
        var truncated = ConvertTruncating<int, UInt256>(-1);
        var signed = ConvertTruncating<UInt256, int>(maximum);
        var one = UInt256.CreateChecked(1);
        var infinity = UInt256.CreateSaturating(double.PositiveInfinity);
        var nan = UInt256.CreateSaturating(double.NaN);

        Assert.Equal(UInt256.One, widened);
        Assert.Equal(42, narrowed);
        Assert.IsType<OverflowException>(negativeError);
        Assert.IsType<OverflowException>(overflowError);
        Assert.Equal(zero, saturated);
        Assert.Equal(maximum, truncated);
        Assert.Equal(-1, signed);
        Assert.Equal(UInt256.One, one);
        Assert.Equal(maximum, infinity);
        Assert.Equal(zero, nan);
    }

    [Fact]
    public void BitOperations_UseFullWidth_WhenAllBitsAreSetOrClear()
    {
        var maximum = UInt256.MaxValue;
        var zero = UInt256.Zero;

        var highestBit = UInt256.Log2(maximum);
        var setBits = UInt256.PopCount(maximum);
        var trailingZeros = UInt256.TrailingZeroCount(zero);
        var leadingZeros = UInt256.LeadingZeroCount(zero);

        Assert.Equal(255U, highestBit);
        Assert.Equal(256U, setBits);
        Assert.Equal(256U, trailingZeros);
        Assert.Equal(256U, leadingZeros);
    }

    [Fact]
    public void UInt256_RoundTrips_WhenParsingAndChangingEndianness()
    {
        var value = new UInt256(0x0123456789ABCDEF, UInt128.MaxValue);
        
        Assert.Equal(value, UInt256.Parse(value.ToString(null, CultureInfo.InvariantCulture), CultureInfo.InvariantCulture));
        Assert.Equal(UInt256.MaxValue, UInt256.Parse(new string('F', 64), NumberStyles.HexNumber, null));
        Assert.Equal(new string('F', 64), UInt256.MaxValue.ToString("X", CultureInfo.InvariantCulture));
        Assert.Equal("0FF", ((UInt256)255U).ToString("X3", CultureInfo.InvariantCulture));
        Assert.Equal("11111111", ((UInt256)255U).ToString("B", CultureInfo.InvariantCulture));
        Assert.False(UInt256.TryParse("-1", null, out _));

        Span<byte> bytes = stackalloc byte[32];
       
        Assert.True(value.TryWriteBigEndian(bytes, out var length));
        Assert.Equal(32, length);
        Assert.True(UInt256.TryReadBigEndian(bytes, true, out var read));
        Assert.Equal(value, read);
        Assert.False(UInt256.TryReadBigEndian(bytes, false, out _));
        Assert.True(value.TryWriteLittleEndian(bytes, out length));
        Assert.True(UInt256.TryReadLittleEndian(bytes, true, out read));
        Assert.Equal(value, read);
        Assert.False(value.TryWriteLittleEndian(bytes[..31], out _));
    }

    private static TTo ConvertChecked<TFrom, TTo>(TFrom value)
        where TFrom : INumberBase<TFrom>
        where TTo : INumberBase<TTo> => TTo.CreateChecked(value);

    private static TTo ConvertSaturating<TFrom, TTo>(TFrom value)
        where TFrom : INumberBase<TFrom>
        where TTo : INumberBase<TTo> => TTo.CreateSaturating(value);

    private static TTo ConvertTruncating<TFrom, TTo>(TFrom value)
        where TFrom : INumberBase<TFrom>
        where TTo : INumberBase<TTo> => TTo.CreateTruncating(value);
}
