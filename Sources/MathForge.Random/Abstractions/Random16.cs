using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using MathForge.Random.Conversion;

namespace MathForge.Random.Abstractions;

/// <summary>
/// Base class for pseudo-random number generators
/// with a native 16-bit output.
/// </summary>
public abstract class Random16 : RandomBase
{
	/// <summary>Returns the next unsigned 16-bit value.</summary>
	public abstract override ushort NextUInt16();

	/// <summary>Returns the next unsigned 32-bit value.</summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override uint NextUInt32()
		=> ((uint)NextUInt16() << 16) | NextUInt16();

	/// <summary>Returns the next unsigned 64-bit value.</summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override ulong NextUInt64()
		=> ((ulong)NextUInt32() << 32) | NextUInt32();

	/// <summary>Returns a single-precision sample in [0, 1).</summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override float NextSingle()
		=> RandomConvert.ToSingle(NextUInt32());

	/// <summary>Returns a Boolean sample from the generator's random bits.</summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override bool NextBoolean()
		=> (NextUInt16() >> 15) != 0;

	/// <summary>Fills the supplied buffer with pseudorandom bytes.</summary>
	/// <param name="buffer">Destination to fill.</param>
	public override void NextBytes(Span<byte> buffer)
	{
		while (buffer.Length >= sizeof(ushort))
		{
			BinaryPrimitives.WriteUInt16LittleEndian(buffer, NextUInt16());
			buffer = buffer[sizeof(ushort)..];
		}

		if (buffer.IsEmpty)
			return;

		buffer[0] = unchecked((byte)NextUInt16());
	}
}