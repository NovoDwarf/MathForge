using System.Runtime.Intrinsics;

namespace MathForge.Buffers.Operations;

public interface IByteOperation<T> where T : unmanaged
{
	static abstract T Apply(T value, T a, T b);
}

public interface IByteOperation :
	IByteOperation<byte>,
	IByteOperation<Vector64<byte>>,
	IByteOperation<Vector128<byte>>,
	IByteOperation<Vector256<byte>>,
	IByteOperation<Vector512<byte>>;

