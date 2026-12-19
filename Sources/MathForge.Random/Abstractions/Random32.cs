using System.Numerics;
using System.Buffers.Binary;
using System.Runtime.CompilerServices;

namespace MathForge.Random.Abstractions;

public abstract class Random32 : IRandom
{
    public abstract uint NextUInt32();

    public T NextFloatingPoint<T>() where T : IFloatingPointIeee754<T>
        => RandomFloatingPoint.Next<T>(this);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public virtual ulong NextUInt64()
    {
        return ((ulong)NextUInt32() << 32) | NextUInt32();
    }

    public int Next()
    {
        return Next(int.MaxValue);
    }

    public int Next(int max)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(max);

        return (int)NextBounded((uint)max);
    }

    public int Next(int min, int max)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(min, max);

        var range = (uint)((long)max - min);

        return (int)(min + (long)NextBounded(range));
    }

    public void NextBytes(Span<byte> buffer)
    {
        while (buffer.Length >= sizeof(uint))
        {
            BinaryPrimitives.WriteUInt32LittleEndian(
                buffer, NextUInt32());

            buffer = buffer[sizeof(uint)..];
        }

        if (buffer.IsEmpty)
            return;

        var value = NextUInt32();

        for (var i = 0; i < buffer.Length; i++)
        {
            buffer[i] = unchecked((byte)value);
            value >>= 8;
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public double NextDouble()
    {
        return (NextUInt64() >> 11) * (1.0 / (1UL << 53));
    }

    public double NextDouble(double min, double max)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(min, max);

        return min + (max - min) * NextDouble();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public float NextSingle()
    {
        return (NextUInt32() >> 8) * (1.0f / (1U << 24));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool NextBoolean()
    {
        return (NextUInt32() >> 31) != 0;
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