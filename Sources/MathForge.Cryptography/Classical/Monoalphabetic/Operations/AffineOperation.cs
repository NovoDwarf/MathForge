using System.Runtime.Intrinsics;
using MathForge.Buffers.Operations;
using MathForge.Numerics.Constants;

namespace MathForge.Cryptography.Classical.Monoalphabetic.Operations;

internal readonly struct AffineOperation : IByteOperation
{
	public static byte Apply(byte value, byte a, byte b)
		=> (byte)((value * a + b) & BitConstants.Mask8);
	
	public static Vector64<byte> Apply(Vector64<byte> value, Vector64<byte> a, Vector64<byte> b)
		=> value * a + b;

	public static Vector128<byte> Apply(Vector128<byte> value, Vector128<byte> a, Vector128<byte> b)
		=> value * a + b;

	public static Vector256<byte> Apply(Vector256<byte> value, Vector256<byte> a, Vector256<byte> b)
		=> value * a + b;

	public static Vector512<byte> Apply(Vector512<byte> value, Vector512<byte> a, Vector512<byte> b)
		=> value * a + b;
}