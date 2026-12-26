using System.Runtime.Intrinsics;

namespace MathForge.Buffers.Operations;

/// <summary>Defines a byte transformation with three operands of the same representation.</summary>
/// <typeparam name="TOperand">Scalar or packed representation of the operands.</typeparam>
public interface IByteOperation<TOperand> where TOperand : unmanaged
{
	/// <summary>Applies the operation to the supplied operands.</summary>
	static abstract TOperand Apply(TOperand value, TOperand a, TOperand b);
}

/// <summary>Defines a byte transformation with three operands of the same representation.</summary>
public interface IByteOperation :
	IByteOperation<byte>,
	IByteOperation<Vector64<byte>>,
	IByteOperation<Vector128<byte>>,
	IByteOperation<Vector256<byte>>,
	IByteOperation<Vector512<byte>>;

