using MathForge.Cryptography.Classical.Polyalphabetic.Keys;
using MathForge.Cryptography.Classical.Polyalphabetic.Operations;
using System.Text;
using MathForge.Buffers.Transformers;

namespace MathForge.Cryptography.Classical.Polyalphabetic;

/// <summary>Uses a repeating key to subtract input bytes from key bytes.</summary>
public sealed class BeaufortCipher : Cipher
{
    private readonly byte[] _key;

    /// <summary>Encodes the supplied text as UTF-8 before constructing the key.</summary>
    public BeaufortCipher(string key) : this(Encoding.UTF8.GetBytes(key)) { }

    /// <summary>Builds the transformation from the supplied key bytes.</summary>
    public BeaufortCipher(ReadOnlySpan<byte> key)
    {
        _key = RepeatingKey.Expand(key);
    }

    /// <summary>Encrypts the input bytes into the caller-provided destination buffer.</summary>
    /// <param name="source">Input bytes to transform.</param>
    /// <param name="destination">Writable buffer sized for the transformed message.</param>
    public override void Encrypt(ReadOnlySpan<byte> source, Span<byte> destination) 
        => SimdRepeatingKeyTransformer<ReverseSubtractOperation>.Transform(source, _key, destination);

    /// <summary>Decrypts the input bytes into the caller-provided destination buffer.</summary>
    /// <param name="source">Input bytes to transform.</param>
    /// <param name="destination">Writable buffer sized for the transformed message.</param>
    public override void Decrypt(ReadOnlySpan<byte> source, Span<byte> destination) 
        => Encrypt(source, destination);
}