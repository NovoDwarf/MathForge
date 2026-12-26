using MathForge.Core;

namespace MathForge.Cryptography;

/// <summary>Defines byte-oriented encryption and decryption with allocating and caller-buffer overloads.</summary>
public abstract class Cipher : MathEntity
{
	/// <summary>Returns the required ciphertext buffer length in bytes for the given plaintext length.</summary>
	/// <param name="length">Input length in bytes.</param>
	public virtual int GetEncryptedLength(int length) => length;

	/// <summary>Returns the required plaintext buffer length in bytes for the given ciphertext length.</summary>
	/// <param name="length">Input length in bytes.</param>
	public virtual int GetDecryptedLength(int length) => length;
	
	/// <summary>Encrypts the input bytes into a newly allocated array.</summary>
	/// <param name="data">Input bytes to transform.</param>
	public virtual byte[] Encrypt(ReadOnlySpan<byte> data)
	{
		var result = new byte[GetEncryptedLength(data.Length)];
		Encrypt(data, result);
		return result;
	}

	/// <summary>Decrypts the input bytes into a newly allocated array.</summary>
	/// <param name="data">Input bytes to transform.</param>
	public virtual byte[] Decrypt(ReadOnlySpan<byte> data)
	{
		var result = new byte[GetDecryptedLength(data.Length)];
		Decrypt(data, result);
		return result;
	}

	/// <summary>Encrypts the input bytes into the caller-provided destination buffer.</summary>
	/// <param name="source">Input bytes to transform.</param>
	/// <param name="destination">Writable buffer sized for the transformed message.</param>
	public abstract void Encrypt(ReadOnlySpan<byte> source, Span<byte> destination);

	/// <summary>Decrypts the input bytes into the caller-provided destination buffer.</summary>
	/// <param name="source">Input bytes to transform.</param>
	/// <param name="destination">Writable buffer sized for the transformed message.</param>
	public abstract void Decrypt(ReadOnlySpan<byte> source, Span<byte> destination);
}