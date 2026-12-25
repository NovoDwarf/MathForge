using System.Buffers.Binary;
using System.Security.Cryptography;
using MathForge.Random.Generators.SplitMix;

namespace MathForge.Random.Seeding;

public static class RandomSeed
{
    public static ushort Create16()
    {
        Span<byte> buffer = stackalloc byte[sizeof(ushort)];

        RandomNumberGenerator.Fill(buffer);

        return BinaryPrimitives.ReadUInt16LittleEndian(buffer);
    }

    public static uint Create32()
    {
        Span<byte> buffer = stackalloc byte[sizeof(uint)];

        RandomNumberGenerator.Fill(buffer);

        return BinaryPrimitives.ReadUInt32LittleEndian(buffer);
    }

    public static ulong Create64()
    {
        Span<byte> buffer = stackalloc byte[sizeof(ulong)];

        RandomNumberGenerator.Fill(buffer);

        return BinaryPrimitives.ReadUInt64LittleEndian(buffer);
    }

    public static UInt128 Create128()
    {
        Span<byte> buffer = stackalloc byte[16];

        RandomNumberGenerator.Fill(buffer);

        return BinaryPrimitives.ReadUInt128LittleEndian(buffer);
    }

    public static void Expand32(uint seed, Span<uint> buffer)
    {
        var random = new SplitMix32(seed);

        for (var index = 0; index < buffer.Length; index++)
            buffer[index] = random.NextUInt32();
    }

    public static void Expand32(ulong seed, Span<uint> buffer)
    {
        var random = new SplitMix64(seed);

        for (var index = 0; index < buffer.Length; index++)
            buffer[index] = random.NextUInt32();
    }

    public static void Expand64(ulong seed, Span<ulong> buffer)
    {
        var random = new SplitMix64(seed);

        for (var index = 0; index < buffer.Length; index++)
            buffer[index] = random.NextUInt64();
    }

    public static uint[] Expand32(uint seed, int length)
    {
        var buffer = new uint[length];

        Expand32(seed, buffer);

        return buffer;
    }

    public static uint[] Expand32(ulong seed, int length)
    {
        var buffer = new uint[length];

        Expand32(seed, buffer);

        return buffer;
    }

    public static ulong[] Expand64(ulong seed, int length)
    {
        var buffer = new ulong[length];

        Expand64(seed, buffer);

        return buffer;
    }
}