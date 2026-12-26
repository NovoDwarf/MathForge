using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Conversion;

namespace MathForge.Random.Abstractions;

/// <summary>Implements bounded and floating-point sampling in terms of primitive random words.</summary>
public abstract class RandomBase : IRandom
{
    /// <summary>Returns the next unsigned 64-bit value.</summary>
    public abstract ulong NextUInt64();
    
    /// <summary>Returns the next unsigned 32-bit value.</summary>
    public abstract uint NextUInt32();
    
    /// <summary>Returns the next unsigned 16-bit value.</summary>
    public abstract ushort NextUInt16();

    /// <summary>Fills the supplied buffer with pseudorandom bytes.</summary>
    /// <param name="buffer">Destination to fill.</param>
    public abstract void NextBytes(Span<byte> buffer);
    
    /// <summary>Returns a single-precision sample in [0, 1).</summary>
    public abstract float NextSingle();
    
    /// <summary>Returns a Boolean sample from the generator's random bits.</summary>
    public abstract bool NextBoolean();

    /// <summary>Returns a sample in [0, 1) in the requested floating-point type.</summary>
    /// <typeparam name="T">Numeric representation of a sample.</typeparam>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public T NextFloatingPoint<T>() where T : IFloatingPointIeee754<T>
        => RandomFloatingPoint.Next<T>(this);

    /// <summary>Returns a nonnegative integer strictly below Int32.MaxValue.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int Next()
        => Next(int.MaxValue);

    /// <summary>Returns an integer in [0, max), or zero when max is zero.</summary>
    /// <param name="max">Exclusive upper bound, or the common value for a zero-width range.</param>
    public int Next(int max)
    {
        MathGuard.ThrowIfNegative(max);
        return (int)NextBounded((uint)max);
    }

    /// <summary>Returns an integer in [min, max), or min when the bounds coincide.</summary>
    /// <param name="min">Inclusive lower bound.</param>
    /// <param name="max">Exclusive upper bound, or the common value for a zero-width range.</param>
    public int Next(int min, int max)
    {
        MathGuard.ThrowIfGreaterThan(min, max);

        var range = (uint)((long)max - min);
        var offset = NextBounded(range);

        return (int)(min + (long)offset);
    }

    /// <summary>Returns a double-precision sample in [0, 1).</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public double NextDouble()
        => RandomConvert.ToDouble(NextUInt64());

    /// <summary>Returns a double in [min, max), or min when the bounds coincide.</summary>
    /// <param name="min">Inclusive lower bound.</param>
    /// <param name="max">Exclusive upper bound, or the common value for a zero-width range.</param>
    public double NextDouble(double min, double max)
    {
        MathGuard.ThrowIfNotFinite(min);
        MathGuard.ThrowIfNotFinite(max);
        MathGuard.ThrowIfGreaterThan(min, max);

        if (NumericUtils.AreEqual(min, max))
            return min;

        var value = NextDouble();
        var result = min * (1.0 - value) + max * value;

        return NumericUtils.GreaterThanOrEqual(result, max)
            ? Math.BitDecrement(max)
            : Math.Max(min, result);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private uint NextBounded(uint bound)
    {
        if (bound == 0)
            return 0;

        var product = (ulong)NextUInt32() * bound;
        var low = unchecked((uint)product);

        if (low >= bound)
            return (uint)(product >> 32);

        var threshold = unchecked(0U - bound) % bound;

        while (low < threshold)
        {
            product = (ulong)NextUInt32() * bound;
            low = unchecked((uint)product);
        }

        return (uint)(product >> 32);
    }
}