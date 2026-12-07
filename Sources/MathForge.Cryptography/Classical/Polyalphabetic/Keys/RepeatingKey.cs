using MathForge.Numerical.NumberTheory;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Cryptography.Classical.Polyalphabetic.Keys;

internal static class RepeatingKey
{
	private const int MaxExpandedLength = 4096;

	public static byte[] Expand(ReadOnlySpan<byte> key)
	{
		MathArgumentException.ThrowIfTrue(key.IsEmpty, nameof(key), "Keyword must not be empty.");

		var gcd = GreatestCommonDivisor.Calculate(key.Length, BitConstants.Bytes512);
		var length = (long)key.Length / gcd * BitConstants.Bytes512;

		if (length > MaxExpandedLength)
			return key.ToArray();

		var expanded = new byte[(int)length];

		for (var i = 0; i < expanded.Length; i += key.Length)
			key.CopyTo(expanded.AsSpan(i));

		return expanded;
	}

	public static byte[] Invert(ReadOnlySpan<byte> key)
	{
		var result = new byte[key.Length];

		for (var i = 0; i < key.Length; i++)
			result[i] = (byte)(-key[i] & BitConstants.Mask8);

		return result;
	}


}