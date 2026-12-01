using MathForge.Cryptography.Classical.Polyalphabetic.Keys;
using MathForge.Cryptography.Classical.Polyalphabetic.Operations;
using System.Text;
using MathForge.Buffers.Transformers;

namespace MathForge.Cryptography.Classical.Polyalphabetic;


public sealed class BeaufortCipher : Cipher
{
    private readonly byte[] _key;

    public BeaufortCipher(string key) : this(Encoding.UTF8.GetBytes(key)) { }

    public BeaufortCipher(ReadOnlySpan<byte> key)
    {
        _key = RepeatingKey.Expand(key);
    }

    public override void Encrypt(ReadOnlySpan<byte> source, Span<byte> destination)
    {
        SimdRepeatingKeyTransformer<ReverseSubtractOperation>.Transform(source, _key, destination);
    }

    public override void Decrypt(ReadOnlySpan<byte> source, Span<byte> destination)
    {
        Encrypt(source, destination);
    }
}