using MathForge.Buffers.Transformers;
using MathForge.Cryptography.Classical.Monoalphabetic.Operations;
using MathForge.Numerics.Constants;

namespace MathForge.Cryptography.Classical.Monoalphabetic;

/// <summary>Shifts byte values by a fixed offset with wraparound.</summary>
public sealed class CaesarCipher : Cipher
{
    private readonly byte _shift;
    private readonly byte _inverseShift;

    /// <summary>Sets the shift applied to each byte.</summary>
    public CaesarCipher(int shift)
    {
        _shift = (byte)(shift & Bits.Mask8);
        _inverseShift = (byte)(-_shift & Bits.Mask8);
    }

    /// <summary>Encrypts the input bytes into the caller-provided destination buffer.</summary>
    /// <param name="source">Input bytes to transform.</param>
    /// <param name="destination">Writable buffer sized for the transformed message.</param>
    public override void Encrypt(ReadOnlySpan<byte> source, Span<byte> destination)
        => SimdByteTransformer<CaesarOperation>.Transform(source, destination, _shift);

    /// <summary>Decrypts the input bytes into the caller-provided destination buffer.</summary>
    /// <param name="source">Input bytes to transform.</param>
    /// <param name="destination">Writable buffer sized for the transformed message.</param>
    public override void Decrypt(ReadOnlySpan<byte> source, Span<byte> destination) 
        => SimdByteTransformer<CaesarOperation>.Transform(source, destination, _inverseShift);
}