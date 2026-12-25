using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using MathForge.Numerics.Constants;
using MathForge.Random.Conversion;

namespace MathForge.Random.Abstractions;

public abstract class Random32 : RandomBase
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override ulong NextUInt64()
        => ((ulong)NextUInt32() << 32) | NextUInt32();

    public abstract override uint NextUInt32();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override ushort NextUInt16()
        => (ushort)(NextUInt32() >> 16);
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override float NextSingle()
        => RandomConvert.ToSingle(NextUInt32());

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override bool NextBoolean()
        => (NextUInt32() >> 31) != 0;

    public override void NextBytes(Span<byte> buffer)
    {
        while (buffer.Length >= sizeof(uint))
        {
            BinaryPrimitives.WriteUInt32LittleEndian(buffer, NextUInt32());
            buffer = buffer[sizeof(uint)..];
        }

        if (buffer.IsEmpty)
            return;

        var value = NextUInt32();

        for (var index = 0; index < buffer.Length; index++)
        {
            buffer[index] = unchecked((byte)value);
            value >>= Bits.Bits8;
        }
    }
}