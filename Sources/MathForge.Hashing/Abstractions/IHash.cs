using System.Numerics;

namespace MathForge.Hashing.Abstractions;

public interface IHash<T> where T : unmanaged, IBinaryInteger<T>, IUnsignedNumber<T>
{
	public T Hash(T value);

	public T Hash(ReadOnlySpan<byte> data);

	public T Combine(T seed, T value);
}


public interface IHash32 : IHash<uint>;

public interface IHash64 : IHash<ulong>;