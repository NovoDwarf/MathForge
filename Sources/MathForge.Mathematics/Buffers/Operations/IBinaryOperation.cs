using System.Runtime.Intrinsics;

namespace MathForge.Buffers.Operations;

public interface IBinaryOperation<T>
	where T : unmanaged
{
	static abstract T Apply(T left, T right);
}

public interface IBinaryOperation :
	IBinaryOperation<byte>,
	IBinaryOperation<Vector64<byte>>,
	IBinaryOperation<Vector128<byte>>,
	IBinaryOperation<Vector256<byte>>,
	IBinaryOperation<Vector512<byte>>;