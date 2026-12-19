using System.Runtime.Intrinsics;

namespace MathForge.Buffers.Operations;

public interface IByteOperation<TOperand> where TOperand : unmanaged
{
	static abstract TOperand Apply(TOperand value, TOperand a, TOperand b);
}

public interface IByteOperation :
	IByteOperation<byte>,
	IByteOperation<Vector64<byte>>,
	IByteOperation<Vector128<byte>>,
	IByteOperation<Vector256<byte>>,
	IByteOperation<Vector512<byte>>;

