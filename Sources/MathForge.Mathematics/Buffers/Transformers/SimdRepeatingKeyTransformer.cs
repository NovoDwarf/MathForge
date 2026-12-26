using MathForge.Buffers.Operations;
using MathForge.Numerics.Exceptions;

namespace MathForge.Buffers.Transformers;

/// <summary>Combines each input byte with a cycling key using the selected operation.</summary>
/// <typeparam name="TOperation">Operation applied to the input elements.</typeparam>
public static class SimdRepeatingKeyTransformer<TOperation> where TOperation : struct, IBinaryOperation
{
	/// <summary>Writes the transformed input into the caller's destination buffer.</summary>
	public static void Transform(ReadOnlySpan<byte> source, ReadOnlySpan<byte> key, Span<byte> destination)
	{
		MathGuard.ThrowIfTrue(key.IsEmpty, nameof(key), "Key must not be empty.");
		MathGuard.ThrowIfLessThan(destination.Length, source.Length, nameof(destination), "Destination buffer is too small.");
		
		destination = destination[..source.Length];

		MathGuard.ThrowIfTrue(key.Overlaps(destination), nameof(key), "Key must not overlap destination.");
		MathGuard.ThrowIfTrue(source.Overlaps(destination, out var offset) && offset != 0, message: "Partial buffer overlap is not supported.");
		
		var index = 0;

		while (index < source.Length)
		{
			var count = Math.Min(key.Length, source.Length - index);

			SimdBinaryTransformer<TOperation>.Transform(source.Slice(index, count), key[..count], destination.Slice(index, count));

			index += count;
		}
	}
}