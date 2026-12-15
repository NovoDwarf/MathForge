using System.Text;
using MathForge.Buffers.Transformers;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Cryptography.Classical.Monoalphabetic;

public sealed class KeywordCipher : Cipher
{
    private readonly byte[] _encryptionMap;
    private readonly byte[] _decryptionMap;

    public KeywordCipher(string keyword) : this(Encoding.UTF8.GetBytes(keyword)) { }

    public KeywordCipher(ReadOnlySpan<byte> keyword)
    {
        MathArgumentException.ThrowIfTrue(keyword.IsEmpty, nameof(keyword), "Keyword must not be empty.");
        
        _encryptionMap = CreateMap(keyword);
        _decryptionMap = LookupTableTransformer.CreateInverseMap(_encryptionMap);
    }

    public override void Encrypt(ReadOnlySpan<byte> source, Span<byte> destination) 
        => LookupTableTransformer.Transform(source, destination, _encryptionMap);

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