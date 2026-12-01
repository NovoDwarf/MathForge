using System.Buffers.Binary;
using System.Security.Cryptography;
using MathForge.Cryptography;
using MathForge.Numerics.Constants;

using System.Buffers.Binary;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Random.Generators;

public sealed class HomophonicSubstitutionCipher : Cipher
{
    private readonly ushort[] _encryptionMap;
    private readonly byte[] _decryptionMap;

    private readonly IRandom _random;

    public HomophonicSubstitutionCipher(long seed) : this(new SplitMix64(seed), new Xoroshiro128PlusPlus(Random.Shared.NextInt64())) { }

    public HomophonicSubstitutionCipher(IRandom permutationRandom, IRandom homophoneRandom)
    {
        ArgumentNullException.ThrowIfNull(permutationRandom);
        ArgumentNullException.ThrowIfNull(homophoneRandom);

        _random = homophoneRandom;

        _encryptionMap = CreateMap(permutationRandom);
        _decryptionMap = CreateInverseMap(_encryptionMap);
    }

    public override int GetEncryptedLength(int length)
    {
        MathArgumentException.ThrowIfNegative(length);

        return checked(length * BitConstants.Bytes16);
    }

    public override int GetDecryptedLength(int length)
    {
        MathArgumentException.ThrowIfNegative(length);
        MathArgumentException.ThrowIfNotZero(length & 1, nameof(length), "Invalid ciphertext length.");
        
        return length >> 1;
    }

    public override void Encrypt(ReadOnlySpan<byte> source, Span<byte> destination)
    {
        var length = GetEncryptedLength(source.Length);

        MathArgumentException.ThrowIfLessThan(destination.Length, length, nameof(destination), "Destination buffer is too small.");

        destination = destination[..length];

        MathArgumentException.ThrowIfTrue(source.Overlaps(destination), nameof(destination), "Overlapping buffers are not supported.");

        Span<byte> random = stackalloc byte[BitConstants.Range8];

        var index = 0;

        while (index < source.Length)
        {
            var count = Math.Min(random.Length, source.Length - index);

            _random.NextBytes(random[..count]);

            for (var i = 0; i < count; i++)
            {
                var value = source[index + i];
                var mapIndex = (random[i] << BitConstants.Bits8) | value;
                var encrypted = _encryptionMap[mapIndex];

                BinaryPrimitives.WriteUInt16LittleEndian(destination[((index + i) << 1)..], encrypted);
            }

            index += count;
        }
    }

    public override void Decrypt(ReadOnlySpan<byte> source, Span<byte> destination)
    {
        var length = GetDecryptedLength(source.Length);

        MathArgumentException.ThrowIfLessThan(destination.Length, length, nameof(destination), "Destination buffer is too small.");

        destination = destination[..length];

        MathArgumentException.ThrowIfTrue(source.Overlaps(destination), nameof(destination), "Overlapping buffers are not supported.");

        for (var i = 0; i < length; i++)
        {
            var value = BinaryPrimitives.ReadUInt16LittleEndian(
                source[(i << 1)..]);

            destination[i] = _decryptionMap[value];
        }
    }

    private static ushort[] CreateMap(IRandom random)
    {
        var map = new ushort[BitConstants.Range16];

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
        var inverse = new byte[BitConstants.Range16];

        for (var i = 0; i < map.Length; i++)
            inverse[map[i]] = (byte)(i & BitConstants.Mask8);

        return inverse;
    }
    
}