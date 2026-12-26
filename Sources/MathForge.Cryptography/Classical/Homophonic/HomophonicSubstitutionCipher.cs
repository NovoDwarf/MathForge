using System.Buffers.Binary;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Random.Generators;
using MathForge.Random.Generators.SplitMix;
using MathForge.Random.Generators.Xoroshiro;

namespace MathForge.Cryptography.Classical.Homophonic;

/// <summary>Represents each input byte by one of several two-byte symbols.</summary>
public sealed class HomophonicSubstitutionCipher : Cipher
{
    private readonly ushort[] _encryptionMap;
    private readonly byte[] _decryptionMap;

    private readonly IRandom _random;

    /// <summary>Initializes the symbol permutation and the random selection among equivalent symbols.</summary>
    public HomophonicSubstitutionCipher(ulong seed) : this(new SplitMix64(seed), new Xoroshiro128PlusPlus(seed)) { }

    /// <summary>Initializes the symbol permutation and the random selection among equivalent symbols.</summary>
    public HomophonicSubstitutionCipher(IRandom permutationRandom, IRandom homophoneRandom)
    {
        MathGuard.ThrowIfNull(permutationRandom);
        MathGuard.ThrowIfNull(homophoneRandom);

        _random = homophoneRandom;

        _encryptionMap = CreateMap(permutationRandom);
        _decryptionMap = CreateInverseMap(_encryptionMap);
    }

    /// <summary>Returns the required ciphertext buffer length in bytes for the given plaintext length.</summary>
    /// <param name="length">Input length in bytes.</param>
    public override int GetEncryptedLength(int length)
    {
        MathGuard.ThrowIfNegative(length);

        return checked(length * Bits.Bytes16);
    }

    /// <summary>Returns the required plaintext buffer length in bytes for the given ciphertext length.</summary>
    /// <param name="length">Input length in bytes.</param>
    public override int GetDecryptedLength(int length)
    {
        MathGuard.ThrowIfNegative(length);
        MathGuard.ThrowIfNotZero(length & 1, nameof(length), "Invalid ciphertext length.");
        
        return length >> 1;
    }

    /// <summary>Encrypts the input bytes into the caller-provided destination buffer.</summary>
    /// <param name="source">Input bytes to transform.</param>
    /// <param name="destination">Writable buffer sized for the transformed message.</param>
    public override void Encrypt(ReadOnlySpan<byte> source, Span<byte> destination)
    {
        var length = GetEncryptedLength(source.Length);

        MathGuard.ThrowIfLessThan(destination.Length, length, nameof(destination), "Destination buffer is too small.");

        destination = destination[..length];

        MathGuard.ThrowIfTrue(source.Overlaps(destination), nameof(destination), "Overlapping buffers are not supported.");

        Span<byte> random = stackalloc byte[Bits.Cardinality8];

        var index = 0;

        while (index < source.Length)
        {
            var count = Math.Min(random.Length, source.Length - index);

            _random.NextBytes(random[..count]);

            for (var i = 0; i < count; i++)
            {
                var value = source[index + i];
                var mapIndex = (random[i] << Bits.Bits8) | value;
                var encrypted = _encryptionMap[mapIndex];

                BinaryPrimitives.WriteUInt16LittleEndian(destination[((index + i) << 1)..], encrypted);
            }

            index += count;
        }
    }

    /// <summary>Decrypts the input bytes into the caller-provided destination buffer.</summary>
    /// <param name="source">Input bytes to transform.</param>
    /// <param name="destination">Writable buffer sized for the transformed message.</param>
    public override void Decrypt(ReadOnlySpan<byte> source, Span<byte> destination)
    {
        var length = GetDecryptedLength(source.Length);

        MathGuard.ThrowIfLessThan(destination.Length, length, nameof(destination), "Destination buffer is too small.");

        destination = destination[..length];

        MathGuard.ThrowIfTrue(source.Overlaps(destination), nameof(destination), "Overlapping buffers are not supported.");

        for (var i = 0; i < length; i++)
        {
            var value = BinaryPrimitives.ReadUInt16LittleEndian(
                source[(i << 1)..]);

            destination[i] = _decryptionMap[value];
        }
    }

    private static ushort[] CreateMap(IRandom random)
    {
        var map = new ushort[Bits.Cardinality16];

        for (var i = 0; i < map.Length; i++)
            map[i] = (ushort)i;

        for (var i = map.Length - 1; i > 0; i--)
        {
            var j = random.Next(i + 1);

            (map[i], map[j]) = (map[j], map[i]);
        }

        return map;
    }

    private static byte[] CreateInverseMap(ReadOnlySpan<ushort> map)
    {
        var inverse = new byte[Bits.Cardinality16];

        for (var i = 0; i < map.Length; i++)
            inverse[map[i]] = (byte)(i & Bits.Mask8);

        return inverse;
    }
    
}