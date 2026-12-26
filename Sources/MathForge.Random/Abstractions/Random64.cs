using System.Numerics;
using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Conversion;

namespace MathForge.Random.Abstractions;

/// <summary>Derives smaller words, bits and byte sequences from 64-bit generator output.</summary>
public abstract class Random64 : RandomBase
{
	/// <summary>Returns the next unsigned 64-bit value.</summary>
	public abstract override ulong NextUInt64();

	/// <summary>Returns the next unsigned 32-bit value.</summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override uint NextUInt32()
		=> (uint)(NextUInt64() >> 32);
	
	/// <summary>Returns the next unsigned 16-bit value.</summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override ushort NextUInt16()
		=> (ushort)(NextUInt64() >> 48);

	/// <summary>Returns a single-precision sample in [0, 1).</summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override float NextSingle()
		=> RandomConvert.ToSingle(NextUInt64());

	/// <summary>Returns a Boolean sample from the generator's random bits.</summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override bool NextBoolean()
		=> (NextUInt64() >> 63) != 0;

	/// <summary>Fills the supplied buffer with pseudorandom bytes.</summary>
	/// <param name="buffer">Destination to fill.</param>
	public override void NextBytes(Span<byte> buffer)
	{
		while (buffer.Length >= sizeof(ulong))
		{
			BinaryPrimitives.WriteUInt64LittleEndian(
				buffer, NextUInt64());

			buffer = buffer[sizeof(ulong)..];
		}

		if (buffer.IsEmpty)
			return;

		var value = NextUInt64();

		for (var index = 0; index < buffer.Length; index++)
		{
			buffer[index] = unchecked((byte)value);
			value >>= Bits.Bits8;
		}
	}
}