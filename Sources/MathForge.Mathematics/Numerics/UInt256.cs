using MathForge.Numerics.Exceptions;
using System.Buffers.Binary;
using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace MathForge.Numerics;

/// <summary>
/// Represents a 256-bit unsigned integer.
/// </summary>
/// <remarks>
/// Stores the value as two 128-bit unsigned integers.
/// Unchecked arithmetic operations use modulo 2^256 semantics.
/// </remarks>
[StructLayout(LayoutKind.Auto)]
public readonly struct UInt256(UInt128 low, UInt128 high = default) : IBinaryInteger<UInt256>, IUnsignedNumber<UInt256>, IMinMaxValue<UInt256>
{
    private const int BitSize = 256;
    private const int HalfBitSize = 128;
    private const int ShiftMask = BitSize - 1;

    public UInt128 Low { get; } = low;
    public UInt128 High { get; } = high;

    public static int Radix => 2;
    
    public static UInt256 AdditiveIdentity => Zero;
    
    public static UInt256 MultiplicativeIdentity => One;
    
    public static UInt256 AllBitsSet => MaxValue;
    
    public static UInt256 Zero => default;

    public static UInt256 One => new(1);

    public static UInt256 MinValue => Zero;

    public static UInt256 MaxValue => new(UInt128.MaxValue, UInt128.MaxValue);

    public bool IsZero => Low == 0 && High == 0;

    public bool IsEven => (Low & 1) == 0;

    #region Arithmetic

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static UInt256 operator +(UInt256 left, UInt256 right)
    {
        unchecked
        {
            var low = left.Low + right.Low;
            var high = left.High + right.High;

            if (low < left.Low)
                high++;

            return new UInt256(low, high);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static UInt256 operator -(UInt256 left, UInt256 right)
    {
        unchecked
        {
            var low = left.Low - right.Low;
            var high = left.High - right.High;

            if (left.Low < right.Low)
                high--;

            return new UInt256(low, high);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static UInt256 operator ++(UInt256 value) => value + One;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static UInt256 operator --(UInt256 value) => value - One;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static UInt256 operator +(UInt256 value) => value;

    #endregion

    #region Bitwise

    public static UInt256 operator &(UInt256 left, UInt256 right) => new(left.Low & right.Low, left.High & right.High);

    public static UInt256 operator |(UInt256 left, UInt256 right) => new(left.Low | right.Low, left.High | right.High);

    public static UInt256 operator ^(UInt256 left, UInt256 right) => new(left.Low ^ right.Low, left.High ^ right.High);

    public static UInt256 operator ~(UInt256 value) => new(~value.Low, ~value.High);

    public static UInt256 operator <<(UInt256 value, int shift)
    {
        shift &= ShiftMask;

        switch (shift)
        {
            case 0: return value;
            case >= HalfBitSize: return new UInt256(0, value.Low << (shift - HalfBitSize));
        }

        var low = value.Low << shift;
        var high = (value.High << shift) | (value.Low >> (HalfBitSize - shift));

        return new UInt256(low, high);
    }

    public static UInt256 operator >>(UInt256 value, int shift)
    {
        shift &= ShiftMask;

        switch (shift)
        {
            case 0: return value;
            case >= HalfBitSize: return new UInt256(value.High >> (shift - HalfBitSize));
        }

        var low = (value.Low >> shift) | (value.High << (HalfBitSize - shift));
        var high = value.High >> shift;

        return new UInt256(low, high);
    }

    public static UInt256 operator >>>(UInt256 value, int shift) => value >> shift;

    #endregion

    #region Comparison

    public static bool operator ==(UInt256 left, UInt256 right) => left.Low == right.Low && left.High == right.High;

    public static bool operator !=(UInt256 left, UInt256 right) => !(left == right);

    public static bool operator <(UInt256 left, UInt256 right) => left.High < right.High || (left.High == right.High && left.Low < right.Low);

    public static bool operator >(UInt256 left, UInt256 right) => right < left;

    public static bool operator <=(UInt256 left, UInt256 right) => !(left > right);

    public static bool operator >=(UInt256 left, UInt256 right) => !(left < right);

    public int CompareTo(UInt256 other)
    {
        var comparison = High.CompareTo(other.High);

        return comparison != 0
            ? comparison
            : Low.CompareTo(other.Low);
    }

    public int CompareTo(object? obj)
    {
        return obj switch
        {
            null => 1,
            UInt256 other => CompareTo(other),
            _ => throw new ArgumentException($"Object must be of type {nameof(UInt256)}.", nameof(obj))
        };
    }

    public bool Equals(UInt256 other) => this == other;

    public override bool Equals(object? obj) => obj is UInt256 other && Equals(other);

    public override int GetHashCode() => HashCode.Combine(Low, High);

    #endregion

    #region Conversions

    public static implicit operator UInt256(byte value) => new(value);

    public static implicit operator UInt256(ushort value) => new(value);

    public static implicit operator UInt256(uint value) => new(value);

    public static implicit operator UInt256(ulong value) => new(value);

    public static implicit operator UInt256(UInt128 value) => new(value);

    public static explicit operator byte(UInt256 value) => unchecked((byte)value.Low);

    public static explicit operator ushort(UInt256 value) => unchecked((ushort)value.Low);

    public static explicit operator uint(UInt256 value) => unchecked((uint)value.Low);

    public static explicit operator ulong(UInt256 value) => unchecked((ulong)value.Low);

    public static explicit operator UInt128(UInt256 value) => value.Low;

    public static implicit operator BigInteger(UInt256 value) => ((BigInteger)value.High << HalfBitSize) | value.Low;

    public static explicit operator UInt256(BigInteger value)
    {
        var mask = (BigInteger.One << HalfBitSize) - 1;
        return new UInt256((UInt128)(value & mask), (UInt128)((value >> HalfBitSize) & mask));
    }

    #endregion

    #region Formatting

    public override string ToString() => ToString(null, CultureInfo.CurrentCulture);

    public string ToString(string? format) => ToString(format, CultureInfo.CurrentCulture);

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        var result = ((BigInteger)this).ToString(format, formatProvider);
       
        if (string.IsNullOrEmpty(format) || result.Length < 2 || result[0] != '0')
            return result;

        var specifier = char.ToUpperInvariant(format[0]);
        
        if (specifier != 'X' && specifier != 'B')
            return result;
      
        var precision = format.Length == 1 ? 0 : int.Parse(format.AsSpan(1), CultureInfo.InvariantCulture);
        var hasSignDigit = specifier == 'B' ? result[1] == '1' : result[1] >= '8';
       
        return hasSignDigit && result.Length > precision ? result[1..] : result;
    }

    #endregion

    public static UInt256 operator -(UInt256 value) => Zero - value;
    
    public static UInt256 operator *(UInt256 left, UInt256 right)
    {
        unchecked
        {
            var leftLow = (ulong)left.Low;
            var leftHigh = (ulong)(left.Low >> 64);
           
            var rightLow = (ulong)right.Low;
            var rightHigh = (ulong)(right.Low >> 64);

            var lowProduct = (UInt128)leftLow * rightLow;
           
            var crossLeft = (UInt128)leftLow * rightHigh;
            var crossRight = (UInt128)leftHigh * rightLow;
            
            var carry = (lowProduct >> 64) + (ulong)crossLeft + (ulong)crossRight;
            
            var low = (carry << 64) | (ulong)lowProduct;
            var high = (UInt128)leftHigh * rightHigh + (crossLeft >> 64) + (crossRight >> 64) + (carry >> 64);
           
            high += left.High * right.Low + left.Low * right.High;
           
            return new UInt256(low, high);
        }
    }

    public static UInt256 operator /(UInt256 left, UInt256 right) => DivRem(left, right).Quotient;
    
    public static UInt256 operator %(UInt256 left, UInt256 right) => DivRem(left, right).Remainder;

    public static (UInt256 Quotient, UInt256 Remainder) DivRem(UInt256 left, UInt256 right)
    {
        MathGuard.ThrowIfZero(right, MathGuardExceptionKind.DivideByZero, null, null);
       
        if (left < right)
            return (Zero, left);

        if (left.High == 0)
        {
            var (smallQuotient, smallRemainder) = UInt128.DivRem(left.Low, right.Low);
            return (new UInt256(smallQuotient), new UInt256(smallRemainder));
        }

        if (right.High == 0 && right.Low <= ulong.MaxValue)
        {
            var divisor = right.Low;
            var high = left.High / divisor;
            var remainder = left.High % divisor;
            var middle = (remainder << 64) | (left.Low >> 64);
            var upper = middle / divisor;
            
            remainder = middle % divisor;
            
            var lower = (remainder << 64) | (ulong)left.Low;
           
            return (new UInt256((upper << 64) | (lower / divisor), high), new UInt256(lower % divisor));
        }

        var quotient = BigInteger.DivRem(left, right, out var remaining);
        
        return ((UInt256)quotient, (UInt256)remaining);
    }

    public static UInt256 operator checked +(UInt256 left, UInt256 right)
    {
        var result = left + right;
        return result < left ? throw new OverflowException() : result;
    }

    public static UInt256 operator checked -(UInt256 left, UInt256 right) => left < right ? throw new OverflowException() : left - right;

    public static UInt256 operator checked *(UInt256 left, UInt256 right) => FromChecked(left * (BigInteger)right);

    public static UInt256 operator checked -(UInt256 value) => value == Zero ? Zero : throw new OverflowException();

    public static UInt256 operator checked ++(UInt256 value) => checked(value + One);
    
    public static UInt256 operator checked --(UInt256 value) => checked(value - One);

    public static explicit operator checked byte(UInt256 value) => checked((byte)CheckedLow(value));
    
    public static explicit operator checked ushort(UInt256 value) => checked((ushort)CheckedLow(value));
    
    public static explicit operator checked uint(UInt256 value) => checked((uint)CheckedLow(value));
    
    public static explicit operator checked ulong(UInt256 value) => checked((ulong)CheckedLow(value));
    
    public static explicit operator checked UInt128(UInt256 value) => CheckedLow(value);
    
    public static explicit operator checked UInt256(BigInteger value) => FromChecked(value);

    private static UInt128 CheckedLow(UInt256 value) => value.High == 0 ? value.Low : throw new OverflowException();

    private static UInt256 FromChecked(BigInteger value) => value.Sign < 0 || value > MaxValue ? throw new OverflowException() : (UInt256)value;
    
    public static UInt256 Abs(UInt256 value) => value;
    
    public static bool IsCanonical(UInt256 value) => true;
    
    public static bool IsComplexNumber(UInt256 value) => false;
    
    public static bool IsEvenInteger(UInt256 value) => value.IsEven;
    
    public static bool IsFinite(UInt256 value) => true;
    
    public static bool IsImaginaryNumber(UInt256 value) => false;
    
    public static bool IsInfinity(UInt256 value) => false;
    
    public static bool IsInteger(UInt256 value) => true;
    
    public static bool IsNaN(UInt256 value) => false;
    
    public static bool IsNegative(UInt256 value) => false;
    
    public static bool IsNegativeInfinity(UInt256 value) => false;
    
    public static bool IsNormal(UInt256 value) => !value.IsZero;
    
    public static bool IsOddInteger(UInt256 value) => !value.IsEven;
    
    public static bool IsPositive(UInt256 value) => true;
    
    public static bool IsPositiveInfinity(UInt256 value) => false;
    
    public static bool IsRealNumber(UInt256 value) => true;
    
    public static bool IsSubnormal(UInt256 value) => false;
    
    static bool INumberBase<UInt256>.IsZero(UInt256 value) => value.IsZero;
    
    public static UInt256 MaxMagnitude(UInt256 left, UInt256 right) => left > right ? left : right;
    
    public static UInt256 MaxMagnitudeNumber(UInt256 left, UInt256 right) => MaxMagnitude(left, right);
    
    public static UInt256 MinMagnitude(UInt256 left, UInt256 right) => left < right ? left : right;
    
    public static UInt256 MinMagnitudeNumber(UInt256 left, UInt256 right) => MinMagnitude(left, right);

    public static bool IsPow2(UInt256 value) => !value.IsZero && (value & (value - One)).IsZero;
    
    public static UInt256 Log2(UInt256 value) => (uint)Math.Max(0, value.GetShortestBitLength() - 1);
    
    public static UInt256 LeadingZeroCount(UInt256 value) => (uint)(BitSize - value.GetShortestBitLength());
    
    public static UInt256 TrailingZeroCount(UInt256 value) => value.Low != 0
        ? UInt128.TrailingZeroCount(value.Low)
        : HalfBitSize + (uint)UInt128.TrailingZeroCount(value.High);
   
    public static UInt256 PopCount(UInt256 value)
        => UInt128.PopCount(value.Low) + UInt128.PopCount(value.High);

    public int GetByteCount() => BitSize / 8;
   
    public int GetShortestBitLength() => High != 0
        ? BitSize - (int)UInt128.LeadingZeroCount(High)
        : HalfBitSize - (int)UInt128.LeadingZeroCount(Low);

    public bool TryWriteBigEndian(Span<byte> destination, out int bytesWritten)
    {
        if (destination.Length < GetByteCount())
        {
            bytesWritten = 0;
            return false;
        }
       
        BinaryPrimitives.WriteUInt128BigEndian(destination, High);
        BinaryPrimitives.WriteUInt128BigEndian(destination[16..], Low);
       
        bytesWritten = GetByteCount();
       
        return true;
    }

    public bool TryWriteLittleEndian(Span<byte> destination, out int bytesWritten)
    {
        if (destination.Length < GetByteCount())
        {
            bytesWritten = 0;
            return false;
        }
        BinaryPrimitives.WriteUInt128LittleEndian(destination, Low);
        BinaryPrimitives.WriteUInt128LittleEndian(destination[16..], High);
        
        bytesWritten = GetByteCount();
      
        return true;
    }

    public static bool TryReadBigEndian(ReadOnlySpan<byte> source, bool isUnsigned, out UInt256 value)
        => TryFromBigInteger(new BigInteger(source, isUnsigned, true), out value);
  
    public static bool TryReadLittleEndian(ReadOnlySpan<byte> source, bool isUnsigned, out UInt256 value)
        => TryFromBigInteger(new BigInteger(source, isUnsigned), out value);

    private static bool TryFromBigInteger(BigInteger number, out UInt256 value)
    {
        if (number.Sign < 0 || number > MaxValue)
        {
            value = Zero;
            return false;
        }
        
        value = (UInt256)number;
        return true;
    }

    public static UInt256 Parse(string s, IFormatProvider? provider) => Parse(s, NumberStyles.Integer, provider);
    
    public static UInt256 Parse(ReadOnlySpan<char> s, IFormatProvider? provider) => Parse(s, NumberStyles.Integer, provider);
   
    public static UInt256 Parse(string s, NumberStyles style, IFormatProvider? provider)
    {
        ArgumentNullException.ThrowIfNull(s);
        return Parse(s.AsSpan(), style, provider);
    }

    public static UInt256 Parse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider)
        => FromChecked(ParseNumber(s, style, provider));

    private static BigInteger ParseNumber(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider)
    {
        s = s.TrimEnd('\0');
        var value = BigInteger.Parse(s, style, provider);
        return UnsignedParsedValue(value, s, style);
    }

    private static BigInteger UnsignedParsedValue(BigInteger value, ReadOnlySpan<char> s, NumberStyles style)
    {
        if (value.Sign >= 0)
            return value;
        
        if (style.HasFlag(NumberStyles.AllowHexSpecifier))
            return value + (BigInteger.One << (4 * s.Trim().Length));
       
        if (style.HasFlag(NumberStyles.AllowBinarySpecifier))
            return value + (BigInteger.One << s.Trim().Length);
        
        return value;
    }

    public static bool TryParse(string? s, IFormatProvider? provider, out UInt256 result)
        => TryParse(s, NumberStyles.Integer, provider, out result);
   
    public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out UInt256 result)
        => TryParse(s, NumberStyles.Integer, provider, out result);
   
    public static bool TryParse(string? s, NumberStyles style, IFormatProvider? provider, out UInt256 result)
        => TryParse(s.AsSpan(), style, provider, out result);
    
    public static bool TryParse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider, out UInt256 result)
    {
        s = s.TrimEnd('\0');
        if (BigInteger.TryParse(s, style, provider, out var value))
            return TryFromBigInteger(UnsignedParsedValue(value, s, style), out result);
      
        result = Zero;
        return false;
    }

    public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
    {
        var text = ToString(format.ToString(), provider);
        
        if (!text.AsSpan().TryCopyTo(destination))
        {
            charsWritten = 0;
            return false;
        }
        
        charsWritten = text.Length;
        return true;
    }

    static bool INumberBase<UInt256>.TryConvertFromChecked<TOther>(TOther value, out UInt256 result)
    {
        result = CreateChecked(value);
        return true;
    }

    static bool INumberBase<UInt256>.TryConvertFromSaturating<TOther>(TOther value, out UInt256 result)
    {
        result = CreateSaturating(value);
        return true;
    }

    static bool INumberBase<UInt256>.TryConvertFromTruncating<TOther>(TOther value, out UInt256 result)
    {
        result = CreateTruncating(value);
        return true;
    }

    static bool INumberBase<UInt256>.TryConvertToChecked<TOther>(UInt256 value, out TOther result)
    {
        result = TOther.CreateChecked((BigInteger)value);
        return true;
    }

    static bool INumberBase<UInt256>.TryConvertToSaturating<TOther>(UInt256 value, out TOther result)
    {
        result = TOther.CreateSaturating((BigInteger)value);
        return true;
    }

    static bool INumberBase<UInt256>.TryConvertToTruncating<TOther>(UInt256 value, out TOther result)
    {
        result = TOther.CreateTruncating((BigInteger)value);
        return true;
    }


    public static UInt256 CreateChecked<TOther>(TOther value) where TOther : INumberBase<TOther>
        => value is UInt256 number ? number : FromChecked(BigInteger.CreateChecked(value));

    public static UInt256 CreateSaturating<TOther>(TOther value) where TOther : INumberBase<TOther>
    {
        if (value is UInt256 same)
            return same;
        
        if (TOther.IsNaN(value) || TOther.IsNegativeInfinity(value))
            return Zero;
       
        if (TOther.IsPositiveInfinity(value))
            return MaxValue;
        
        var number = BigInteger.CreateSaturating(value);
        return number.Sign < 0 ? Zero : number > MaxValue ? MaxValue : (UInt256)number;
    }

    public static UInt256 CreateTruncating<TOther>(TOther value) where TOther : INumberBase<TOther>
    {
        if (value is UInt256 number)
            return number;
        
        if (typeof(TOther) == typeof(double) || typeof(TOther) == typeof(float) || typeof(TOther) == typeof(Half) || typeof(TOther) == typeof(decimal) || TOther.IsNaN(value) || TOther.IsInfinity(value))
            return CreateSaturating(value);

        return (UInt256)BigInteger.CreateTruncating(value);
    }
}
