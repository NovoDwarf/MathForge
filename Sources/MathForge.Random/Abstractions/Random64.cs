using System.Numerics;
using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Conversion;

namespace MathForge.Random.Abstractions;

public abstract class Random64 : RandomBase
{
	public abstract override ulong NextUInt64();

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override uint NextUInt32()
		=> (uint)(NextUInt64() >> 32);
	
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override ushort NextUInt16()
		=> (ushort)(NextUInt64() >> 48);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override float NextSingle()
		=> RandomConvert.ToSingle(NextUInt64());

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public override bool NextBoolean()
		=> (NextUInt64() >> 63) != 0;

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