using MathForge.Cryptography.Classical.Polyalphabetic.Keys;
using MathForge.Cryptography.Classical.Polyalphabetic.Operations;
using System.Text;
using MathForge.Buffers.Transformers;

namespace MathForge.Cryptography.Classical.Polyalphabetic;


public sealed class VigenereCipher : Cipher
{
	private readonly byte[] _encryptionKey;
	private readonly byte[] _decryptionKey;
	
	public VigenereCipher(string key) : this(Encoding.UTF8.GetBytes(key)) { }

	public VigenereCipher(ReadOnlySpan<byte> key)
	{
		_encryptionKey = RepeatingKey.Expand(key);
		_decryptionKey = RepeatingKey.Invert(_encryptionKey);
	}

	public override void Encrypt(ReadOnlySpan<byte> source, Span<byte> destination)
	{
		SimdRepeatingKeyTransformer<AddOperation>.Transform(source, _encryptionKey, destination);
	}

	public override void Decrypt(ReadOnlySpan<byte> source, Span<byte> destination)
	{
		SimdRepeatingKeyTransformer<AddOperation>.Transform(source, _decryptionKey, destination);
	}
}