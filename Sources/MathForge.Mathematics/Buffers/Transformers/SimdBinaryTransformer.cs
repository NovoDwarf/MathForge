using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using MathForge.Buffers.Operations;
using MathForge.Numerics.Exceptions;

namespace MathForge.Buffers.Transformers;

internal static class SimdBinaryTransformer<TOperation>
	where TOperation : struct, IBinaryOperation
{
	public static void Transform(ReadOnlySpan<byte> left, ReadOnlySpan<byte> right, Span<byte> destination)
	{
		MathArgumentException.ThrowIfNotEquals(left.Length, right.Length, nameof(left), "Operand lengths must be equal.");
		MathArgumentException.ThrowIfLessThan(destination.Length, left.Length, nameof(destination), "Destination buffer is too small.");

		destination = destination[..left.Length];

		MathArgumentException.ThrowIfTrue(left.Overlaps(destination, out var lOffset) && lOffset != 0, message: "Partial buffer overlap is not supported.");
		MathArgumentException.ThrowIfTrue(right.Overlaps(destination, out var rOffset) && rOffset != 0, message: "Partial buffer overlap is not supported.");
		
		var index = 0;

		if (Vector512.IsHardwareAccelerated)
			index = TransformBlocks<Vector512<byte>, TOperation>(left, right, destination, index);

		if (Vector256.IsHardwareAccelerated)
			index = TransformBlocks<Vector256<byte>, TOperation>(left, right, destination, index);

		if (Vector128.IsHardwareAccelerated)
			index = TransformBlocks<Vector128<byte>, TOperation>(left, right, destination, index);

		if (Vector64.IsHardwareAccelerated)
			index = TransformBlocks<Vector64<byte>, TOperation>(left, right, destination, index);

		for (; index < left.Length; index++)
		{
			destination[index] = TOperation.Apply(left[index], right[index]);
		}
	}

	private static int TransformBlocks<T, TOp>(ReadOnlySpan<byte> left, ReadOnlySpan<byte> right, Span<byte> destination, int index)
		where T : unmanaged
		where TOp : struct, IBinaryOperation<T>
	{
		var lhs = MemoryMarshal.Cast<byte, T>(left[index..]);
		var rhs = MemoryMarshal.Cast<byte, T>(right[index..]);
		var dst = MemoryMarshal.Cast<byte, T>(destination[index..]);

		for (var i = 0; i < lhs.Length; i++)
			dst[i] = TOp.Apply(lhs[i], rhs[i]);

		return index + lhs.Length * Unsafe.SizeOf<T>();
	}
	
}