using System.Runtime.Intrinsics;
using MathForge.Buffers.Operations;
using MathForge.Numerics.Constants;

namespace MathForge.Cryptography.Classical.Polyalphabetic.Operations;

internal readonly struct ReverseSubtractOperation : IBinaryOperation
{
	public static byte Apply(byte left, byte right)
		=> (byte)((right - left) & BitConstants.Mask8);

	public static Vector64<byte> Apply(Vector64<byte> left, Vector64<byte> right)
		=> right - left;

	public static Vector128<byte> Apply(Vector128<byte> left, Vector128<byte> right)
		=> right - left;

	public static Vector256<byte> Apply(Vector256<byte> left, Vector256<byte> right)
		=> right - left;

	public static Vector512<byte> Apply(Vector512<byte> left, Vector512<byte> right)
		=> right - left;
}