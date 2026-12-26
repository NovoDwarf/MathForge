using System.Numerics;

namespace MathForge.Hashing.Abstractions;

/// <summary>Maps numeric values and byte sequences to fixed-width hashes.</summary>
/// <typeparam name="T">Unsigned word type used for input and hash values.</typeparam>
public interface IHash<T> where T : unmanaged, IBinaryInteger<T>, IUnsignedNumber<T>
{
	/// <summary>Computes the hash of one numeric word.</summary>
	public T Hash(T value);

	/// <summary>Hashes the supplied bytes in sequence, including any incomplete final word.</summary>
	public T Hash(ReadOnlySpan<byte> data);

	/// <summary>Incorporates another word into the running hash.</summary>
	public T Combine(T seed, T value);
}