using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Buffers.Transformers;

/// <summary>Maps individual bytes through a substitution table.</summary>
public static class LookupTableTransformer
{
	/// <summary>Writes the transformed input into the caller's destination buffer.</summary>
	public static void Transform(ReadOnlySpan<byte> source, Span<byte> destination, ReadOnlySpan<byte> table)
	{
		MathGuard.ThrowIfLessThan(destination.Length, source.Length, nameof(destination), "Destination buffer is too small.");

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

	/// <summary>Builds the reverse lookup for a one-to-one byte mapping.</summary>
	public static byte[] CreateInverseMap(ReadOnlySpan<byte> map)
	{
		MathGuard.ThrowIfNotEquals(map.Length, Bits.Cardinality8, nameof(map), "Invalid substitution map length.");
		
		var inverse = new byte[Bits.Cardinality8];

		Span<ulong> bitmap = stackalloc ulong[Bits.Cardinality8 / Bits.Bits64];

		bitmap.Clear();

		for (var i = 0; i < map.Length; i++)
		{
			var value = map[i];

			MathGuard.ThrowIfTrue(!TrySetBit(bitmap, value), nameof(map), "The substitution map must be bijective.");
			
			inverse[value] = (byte)i;
		}

		return inverse;
	}

	/// <summary>Marks a value in a bit set and reports whether it was previously absent.</summary>
	public static bool TrySetBit(Span<ulong> bitmap, byte value)
	{
		var index = value >> Bits.Log2Bits64;
		var mask = 1UL << (value & (Bits.Bits64 - 1));

		ref var word = ref bitmap[index];

		if ((word & mask) != 0)
			return false;

		word |= mask;

		return true;
	}
}