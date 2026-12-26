using MathForge.Cryptography.Classical.Polyalphabetic.Keys;
using MathForge.Cryptography.Classical.Polyalphabetic.Operations;
using System.Text;
using MathForge.Buffers.Transformers;

namespace MathForge.Cryptography.Classical.Polyalphabetic;


/// <summary>Applies a repeating sequence of byte shifts.</summary>
public sealed class VigenereCipher : Cipher
{
	private readonly byte[] _encryptionKey;
	private readonly byte[] _decryptionKey;
	
	/// <summary>Encodes the supplied text as UTF-8 before constructing the key.</summary>
	public VigenereCipher(string key) : this(Encoding.UTF8.GetBytes(key)) { }

	/// <summary>Builds the transformation from the supplied key bytes.</summary>
	public VigenereCipher(ReadOnlySpan<byte> key)
	{
		_encryptionKey = RepeatingKey.Expand(key);
		_decryptionKey = RepeatingKey.Invert(_encryptionKey);
	}

	/// <summary>Encrypts the input bytes into the caller-provided destination buffer.</summary>
	/// <param name="source">Input bytes to transform.</param>
	/// <param name="destination">Writable buffer sized for the transformed message.</param>
	public override void Encrypt(ReadOnlySpan<byte> source, Span<byte> destination) 
		=> SimdRepeatingKeyTransformer<AddOperation>.Transform(source, _encryptionKey, destination);

	/// <summary>Decrypts the input bytes into the caller-provided destination buffer.</summary>
	/// <param name="source">Input bytes to transform.</param>
	/// <param name="destination">Writable buffer sized for the transformed message.</param>
	public override void Decrypt(ReadOnlySpan<byte> source, Span<byte> destination) 
		=> SimdRepeatingKeyTransformer<AddOperation>.Transform(source, _decryptionKey, destination);
}