using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Buffers.Transformers;

public static class LookupTableTransformer
{
	public static void Transform(ReadOnlySpan<byte> source, Span<byte> destination, ReadOnlySpan<byte> table)
	{
		MathArgumentException.ThrowIfLessThan(destination.Length, source.Length, nameof(destination), "Destination buffer is too small.");

		destination = destination[..source.Length];

		if (source.Overlaps(destination, out var offset) && offset > 0)
		{
			for (var i = source.Length - 1; i >= 0; i--)
				destination[i] = table[source[i]];

			return;
		}

		for (var i = 0; i < source.Length; i++)
			destination[i] = table[source[i]];
	}

	public static byte[] CreateInverseMap(ReadOnlySpan<byte> map)
	{
		MathArgumentException.ThrowIfNotEquals(map.Length, BitConstants.Range8, nameof(map), "Invalid substitution map length.");
		
		var inverse = new byte[BitConstants.Range8];

		Span<ulong> bitmap = stackalloc ulong[BitConstants.Range8 / BitConstants.Bits64];

		bitmap.Clear();

		for (var i = 0; i < map.Length; i++)
		{
			var value = map[i];

			MathArgumentException.ThrowIfTrue(!TrySetBit(bitmap, value), nameof(map), "The substitution map must be bijective.");
			
			inverse[value] = (byte)i;
		}

		return inverse;
	}

	public static bool TrySetBit(Span<ulong> bitmap, byte value)
	{
		var index = value >> BitConstants.Shift64;
		var mask = 1UL << (value & (BitConstants.Bits64 - 1));

		ref var word = ref bitmap[index];

		if ((word & mask) != 0)
			return false;

		word |= mask;

		return true;
	}
}