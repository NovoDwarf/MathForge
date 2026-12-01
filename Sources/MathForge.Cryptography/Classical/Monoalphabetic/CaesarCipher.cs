using MathForge.Buffers.Transformers;
using MathForge.Cryptography.Classical.Monoalphabetic.Operations;
using MathForge.Numerics.Constants;

namespace MathForge.Cryptography.Classical.Monoalphabetic;

public sealed class CaesarCipher : Cipher
{
    private readonly byte _shift;
    private readonly byte _inverseShift;

    public CaesarCipher(int shift)
    {
        _shift = (byte)(shift & BitConstants.Mask8);
        _inverseShift = (byte)(-_shift & BitConstants.Mask8);
    }

    public override void Encrypt(ReadOnlySpan<byte> source, Span<byte> destination)
    {
        SimdByteTransformer<CaesarOperation>.Transform(source, destination, _shift);
    }

    public override void Decrypt(ReadOnlySpan<byte> source, Span<byte> destination)
    {
        SimdByteTransformer<CaesarOperation>.Transform(source, destination, _inverseShift);
    }
}