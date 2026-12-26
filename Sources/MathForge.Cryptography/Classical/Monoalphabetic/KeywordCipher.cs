using System.Text;
using MathForge.Buffers.Transformers;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Cryptography.Classical.Monoalphabetic;

/// <summary>Constructs a substitution alphabet from a keyword.</summary>
public sealed class KeywordCipher : Cipher
{
    private readonly byte[] _encryptionMap;
    private readonly byte[] _decryptionMap;

    /// <summary>Encodes the supplied text as UTF-8 before constructing the key.</summary>
    public KeywordCipher(string keyword) : this(Encoding.UTF8.GetBytes(keyword)) { }

    /// <summary>Builds the transformation from the supplied key bytes.</summary>
    public KeywordCipher(ReadOnlySpan<byte> keyword)
    {
        MathGuard.ThrowIfTrue(keyword.IsEmpty, nameof(keyword), "Keyword must not be empty.");
        
        _encryptionMap = CreateMap(keyword);
        _decryptionMap = LookupTableTransformer.CreateInverseMap(_encryptionMap);
    }

    /// <summary>Encrypts the input bytes into the caller-provided destination buffer.</summary>
    /// <param name="source">Input bytes to transform.</param>
    /// <param name="destination">Writable buffer sized for the transformed message.</param>
    public override void Encrypt(ReadOnlySpan<byte> source, Span<byte> destination) 
        => LookupTableTransformer.Transform(source, destination, _encryptionMap);

    /// <summary>Decrypts the input bytes into the caller-provided destination buffer.</summary>
    /// <param name="source">Input bytes to transform.</param>
    /// <param name="destination">Writable buffer sized for the transformed message.</param>
    public override void Decrypt(ReadOnlySpan<byte> source, Span<byte> destination)
        => LookupTableTransformer.Transform(source, destination, _decryptionMap);

    private static byte[] CreateMap(ReadOnlySpan<byte> keyword)
    {
        var map = new byte[Bits.Cardinality8];

        Span<ulong> bitmap = stackalloc ulong[Bits.Cardinality8 / Bits.Bits64];

        bitmap.Clear();

        var index = 0;

        foreach (var value in keyword)
        {
            if (LookupTableTransformer.TrySetBit(bitmap, value))
                map[index++] = value;
        }

        for (var i = 0; i < map.Length; i++)
        {
            var value = (byte)i;

            if (LookupTableTransformer.TrySetBit(bitmap, value))
                map[index++] = value;
        }

        return map;
    }
}