using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Conversion;

namespace MathForge.Random.Abstractions;

public abstract class RandomBase : IRandom
{
    public abstract ulong NextUInt64();
    
    public abstract uint NextUInt32();
    
    public abstract ushort NextUInt16();

    public abstract void NextBytes(Span<byte> buffer);
    
    public abstract float NextSingle();
    
    public abstract bool NextBoolean();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public T NextFloatingPoint<T>() where T : IFloatingPointIeee754<T>
        => RandomFloatingPoint.Next<T>(this);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int Next()
        => Next(int.MaxValue);

    public int Next(int max)
    {
        MathGuard.ThrowIfNegative(max);
        return (int)NextBounded((uint)max);
    }

    public int Next(int min, int max)
    {
        MathGuard.ThrowIfGreaterThan(min, max);

        var range = (uint)((long)max - min);
        var offset = NextBounded(range);

        return (int)(min + (long)offset);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public double NextDouble()
        => RandomConvert.ToDouble(NextUInt64());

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