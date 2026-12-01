using MathForge.Buffers.Transformers;
using MathForge.Cryptography.Classical.Monoalphabetic.Operations;

namespace MathForge.Cryptography.Classical.Monoalphabetic;

public sealed class AtbashCipher : Cipher
{
    public override void Encrypt(ReadOnlySpan<byte> source, Span<byte> destination)
    {
        Transform(source, destination);
    }

    public override void Decrypt(ReadOnlySpan<byte> source, Span<byte> destination)
    {
        Transform(source, destination);
    }

    public void Transform(ReadOnlySpan<byte> source, Span<byte> destination)
    {
        SimdByteTransformer<AtbashOperation>.Transform(source, destination);
    }
}