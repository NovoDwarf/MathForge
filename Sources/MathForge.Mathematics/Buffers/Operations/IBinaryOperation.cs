using System.Runtime.Intrinsics;

namespace MathForge.Buffers.Operations;

/// <summary>Defines a two-input operation on scalar or packed operands.</summary>
/// <typeparam name="TOperand">Scalar or packed representation of the operands.</typeparam>
public interface IBinaryOperation<TOperand> where TOperand : unmanaged
{
	/// <summary>Applies the operation to the supplied operands.</summary>
	static abstract TOperand Apply(TOperand left, TOperand right);
}

/// <summary>Defines a two-input operation on scalar or packed operands.</summary>
public interface IBinaryOperation :
	IBinaryOperation<byte>,
	IBinaryOperation<Vector64<byte>>,
	IBinaryOperation<Vector128<byte>>,
	IBinaryOperation<Vector256<byte>>,
	IBinaryOperation<Vector512<byte>>;