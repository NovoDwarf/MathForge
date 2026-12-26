using System.Buffers.Binary;
using System.Security.Cryptography;
using MathForge.Random.Generators.SplitMix;

namespace MathForge.Random.Seeding;

/// <summary>Obtains seeds from the system random source and expands seeds into generator state.</summary>
public static class RandomSeed
{
    /// <summary>Reads a 16-bit seed from the system random source.</summary>
    public static ushort Create16()
    {
        Span<byte> buffer = stackalloc byte[sizeof(ushort)];

        RandomNumberGenerator.Fill(buffer);

        return BinaryPrimitives.ReadUInt16LittleEndian(buffer);
    }

    /// <summary>Reads a 32-bit seed from the system random source.</summary>
    public static uint Create32()
    {
        Span<byte> buffer = stackalloc byte[sizeof(uint)];

        RandomNumberGenerator.Fill(buffer);

        return BinaryPrimitives.ReadUInt32LittleEndian(buffer);
    }

    /// <summary>Reads a 64-bit seed from the system random source.</summary>
    public static ulong Create64()
    {
        Span<byte> buffer = stackalloc byte[sizeof(ulong)];

        RandomNumberGenerator.Fill(buffer);

        return BinaryPrimitives.ReadUInt64LittleEndian(buffer);
    }

    /// <summary>Reads a 128-bit seed from the system random source.</summary>
    public static UInt128 Create128()
    {
        Span<byte> buffer = stackalloc byte[16];

        RandomNumberGenerator.Fill(buffer);

        return BinaryPrimitives.ReadUInt128LittleEndian(buffer);
    }

    /// <summary>Deterministically expands the seed into a sequence of 32-bit state words.</summary>
    /// <param name="seed">Seed used to reproduce the initial state.</param>
    /// <param name="buffer">Destination to fill.</param>
    public static void Expand32(uint seed, Span<uint> buffer)
    {
        var random = new SplitMix32(seed);

        for (var index = 0; index < buffer.Length; index++)
            buffer[index] = random.NextUInt32();
    }

    /// <summary>Deterministically expands the seed into a sequence of 32-bit state words.</summary>
    /// <param name="seed">Seed used to reproduce the initial state.</param>
    /// <param name="buffer">Destination to fill.</param>
    public static void Expand32(ulong seed, Span<uint> buffer)
    {
        var random = new SplitMix64(seed);

        for (var index = 0; index < buffer.Length; index++)
            buffer[index] = random.NextUInt32();
    }

    /// <summary>Deterministically expands the seed into a sequence of 64-bit state words.</summary>
    /// <param name="seed">Seed used to reproduce the initial state.</param>
    /// <param name="buffer">Destination to fill.</param>
    public static void Expand64(ulong seed, Span<ulong> buffer)
    {
        var random = new SplitMix64(seed);

        for (var index = 0; index < buffer.Length; index++)
            buffer[index] = random.NextUInt64();
    }

    /// <summary>Deterministically expands the seed into a sequence of 32-bit state words.</summary>
    /// <param name="seed">Seed used to reproduce the initial state.</param>
    /// <param name="length">Number of elements requested.</param>
    public static uint[] Expand32(uint seed, int length)
    {
        var buffer = new uint[length];

        Expand32(seed, buffer);

        return buffer;
    }

    /// <summary>Deterministically expands the seed into a sequence of 32-bit state words.</summary>
    /// <param name="seed">Seed used to reproduce the initial state.</param>
    /// <param name="length">Number of elements requested.</param>
    public static uint[] Expand32(ulong seed, int length)
    {
        var buffer = new uint[length];

        Expand32(seed, buffer);

        return buffer;
    }

    /// <summary>Deterministically expands the seed into a sequence of 64-bit state words.</summary>
    /// <param name="seed">Seed used to reproduce the initial state.</param>
    /// <param name="length">Number of elements requested.</param>
    public static ulong[] Expand64(ulong seed, int length)
    {
        var buffer = new ulong[length];

        Expand64(seed, buffer);

        return buffer;
    }
}