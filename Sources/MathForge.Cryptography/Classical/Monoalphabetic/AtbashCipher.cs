using MathForge.Buffers.Transformers;
using MathForge.Cryptography.Classical.Monoalphabetic.Operations;

namespace MathForge.Cryptography.Classical.Monoalphabetic;

/// <summary>Reflects each byte across the midpoint of the byte alphabet. The same mapping reverses the transformation.</summary>
public sealed class AtbashCipher : Cipher
{
    /// <summary>Encrypts the input bytes into the caller-provided destination buffer.</summary>
    /// <param name="source">Input bytes to transform.</param>
    /// <param name="destination">Writable buffer sized for the transformed message.</param>
    public override void Encrypt(ReadOnlySpan<byte> source, Span<byte> destination) 
        => Transform(source, destination);

    /// <summary>Decrypts the input bytes into the caller-provided destination buffer.</summary>
    /// <param name="source">Input bytes to transform.</param>
    /// <param name="destination">Writable buffer sized for the transformed message.</param>
    public override void Decrypt(ReadOnlySpan<byte> source, Span<byte> destination)
        => Transform(source, destination);

    /// <summary>Writes the transformed input into the caller's destination buffer.</summary>
    /// <param name="source">Input bytes to transform.</param>
    /// <param name="destination">Writable buffer sized for the transformed message.</param>
    public static void Transform(ReadOnlySpan<byte> source, Span<byte> destination) 
        => SimdByteTransformer<AtbashOperation>.Transform(source, destination);
}