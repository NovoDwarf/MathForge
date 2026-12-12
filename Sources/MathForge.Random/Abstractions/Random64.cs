using System.Numerics;
using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Utilities;

namespace MathForge.Random.Abstractions;

public abstract class Random64 : IRandom
{
	public abstract ulong NextUInt64();

	public T NextFloatingPoint<T>() where T : IFloatingPointIeee754<T>
	    => RandomFloatingPoint.Next<T>(this);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public uint NextUInt32()
	{
		return (uint)(NextUInt64() >> 32);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int Next()
	{
		return Next(int.MaxValue);
	}

	public int Next(int max)
	{
		MathArgumentException.ThrowIfNegativeOrZero(max);

		return (int)NextBounded((uint)max);
	}

	public int Next(int min, int max)
	{
		MathArgumentException.ThrowIfGreaterThanOrEqual(min, max);

		var range = (uint)((long)max - min);
		var offset = NextBounded(range);

		return (int)((long)min + offset);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private uint NextBounded(uint range)
	{
		var product = (ulong)NextUInt32() * range;
		var low = unchecked((uint)product);

		if (low >= range) 
			return (uint)(product >> 32);
        
		var threshold = unchecked(0U - range) % range;

		while (low < threshold)
		{
			product = (ulong)NextUInt32() * range;
			low = unchecked((uint)product);
		}

		return (uint)(product >> 32);
	}

	public void NextBytes(Span<byte> buffer)
	{
		var offset = 0;

		while (buffer.Length - offset >= sizeof(ulong))
		{
			BinaryPrimitives.WriteUInt64LittleEndian(buffer[offset..], NextUInt64());
			offset += sizeof(ulong);
		}

		if (offset == buffer.Length)
			return;

		var value = NextUInt64();

		for (var i = offset; i < buffer.Length; i++)
		{
			buffer[i] = unchecked((byte)value);
			value >>= BitConstants.Bits8;
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public double NextDouble()
	{
		return RandomConvert.ToDouble(NextUInt64());
	}

	public double NextDouble(double min, double max)
	{
		MathArgumentException.ThrowIfNotFinite(min);
		MathArgumentException.ThrowIfNotFinite(max);
		MathArgumentException.ThrowIfGreaterThanOrEqual(min, max);

		var value = NextDouble();
		var result = min * (1.0 - value) + max * value;

		return result >= max 
			? Math.BitDecrement(max)
			: Math.Max(min, result);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public float NextSingle()
	{
		return RandomConvert.ToSingle(NextUInt64());
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool NextBoolean()
	{
		return NextUInt64() >> 63 != 0;
	}
}