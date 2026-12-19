using System.Runtime.Intrinsics;

namespace MathForge.Buffers.Operations;

public interface IBinaryOperation<TOperand> where TOperand : unmanaged
{
	static abstract TOperand Apply(TOperand left, TOperand right);
}

public interface IBinaryOperation :
	IBinaryOperation<byte>,
	IBinaryOperation<Vector64<byte>>,
	IBinaryOperation<Vector128<byte>>,
	IBinaryOperation<Vector256<byte>>,
	IBinaryOperation<Vector512<byte>>;