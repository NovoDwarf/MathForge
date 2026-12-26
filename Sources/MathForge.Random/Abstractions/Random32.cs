using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using MathForge.Numerics.Constants;
using MathForge.Random.Conversion;

namespace MathForge.Random.Abstractions;

/// <summary>Builds larger outputs and byte sequences from 32-bit generator output.</summary>
public abstract class Random32 : RandomBase
{
    /// <summary>Returns the next unsigned 64-bit value.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override ulong NextUInt64()
        => ((ulong)NextUInt32() << 32) | NextUInt32();

    /// <summary>Returns the next unsigned 32-bit value.</summary>
    public abstract override uint NextUInt32();

    /// <summary>Returns the next unsigned 16-bit value.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override ushort NextUInt16()
        => (ushort)(NextUInt32() >> 16);
    
    /// <summary>Returns a single-precision sample in [0, 1).</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override float NextSingle()
        => RandomConvert.ToSingle(NextUInt32());

    /// <summary>Returns a Boolean sample from the generator's random bits.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override bool NextBoolean()
        => (NextUInt32() >> 31) != 0;

    /// <summary>Fills the supplied buffer with pseudorandom bytes.</summary>
    /// <param name="buffer">Destination to fill.</param>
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