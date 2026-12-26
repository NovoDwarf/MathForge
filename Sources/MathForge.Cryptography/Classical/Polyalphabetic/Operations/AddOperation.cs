using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics;
using MathForge.Buffers.Operations;
using MathForge.Numerics.Constants;

namespace MathForge.Cryptography.Classical.Polyalphabetic.Operations;

/// <summary>Adds the operands using the byte operation contract.</summary>
public readonly struct AddOperation : IBinaryOperation
{
	/// <summary>Applies the operation to the supplied operands.</summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static byte Apply(byte left, byte right) => (byte)((left + right) & Bits.Mask8);

	/// <summary>Applies the operation to the supplied operands.</summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector64<byte> Apply(Vector64<byte> left, Vector64<byte> right)
		=> left + right;

	/// <summary>Applies the operation to the supplied operands.</summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector128<byte> Apply(Vector128<byte> left, Vector128<byte> right)
		=> left + right;

	/// <summary>Applies the operation to the supplied operands.</summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector256<byte> Apply(Vector256<byte> left, Vector256<byte> right)
		=> left + right;

	/// <summary>Applies the operation to the supplied operands.</summary>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector512<byte> Apply(Vector512<byte> left, Vector512<byte> right)
		=> left + right;
}