using MathForge.Core;

namespace MathForge.Cryptography;

public abstract class Cipher : MathEntity
{
	public virtual int GetEncryptedLength(int length) => length;

	public virtual int GetDecryptedLength(int length) => length;
	
	public virtual byte[] Encrypt(ReadOnlySpan<byte> data)
	{
		var result = new byte[GetEncryptedLength(data.Length)];
		Encrypt(data, result);
		return result;
	}

	public virtual byte[] Decrypt(ReadOnlySpan<byte> data)
	{
		var result = new byte[GetDecryptedLength(data.Length)];
		Decrypt(data, result);
		return result;
	}

	public abstract void Encrypt(ReadOnlySpan<byte> source, Span<byte> destination);

	public abstract void Decrypt(ReadOnlySpan<byte> source, Span<byte> destination);
}