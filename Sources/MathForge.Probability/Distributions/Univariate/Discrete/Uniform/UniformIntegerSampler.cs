using System.Buffers.Binary;
using System.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.Uniform;

/// <summary>Generates random samples from the uniform integer distribution.</summary>
public static class UniformIntegerSampler
{
	private static readonly BigInteger UInt64Range = BigInteger.One << 64;

	#region Sampling

	/// <summary>Draws a nonnegative integer strictly below the bound.</summary>
	public static ulong NextBelow(IRandom random, ulong bound)
	{
		ArgumentNullException.ThrowIfNull(random);
		MathArgumentException.ThrowIfZero(bound);

		if (bound == 1)
			return 0;

		var threshold = unchecked(0UL - bound) % bound;

		ulong value;

		do
		{
			value = random.NextUInt64();
		}
		while (value < threshold);

		return value % bound;
	}

	/// <summary>Draws a nonnegative integer strictly below the bound.</summary>
	public static BigInteger NextBelow(IRandom random, BigInteger bound)
	{
		ArgumentNullException.ThrowIfNull(random);
		MathArgumentException.ThrowIfLessThanOrEqual(bound, BigInteger.Zero);

		if (bound.IsOne)
			return BigInteger.Zero;

		if (bound <= ulong.MaxValue)
			return NextBelow(random, ulong.CreateChecked(bound));

		if (bound == UInt64Range)
			return random.NextUInt64();

		var bitCount = (bound - BigInteger.One).GetBitLength();
		var byteCount = checked((int)((bitCount + 7) / 8));
		var unusedBits = (int)((long)byteCount * 8 - bitCount);
		var mask = (byte)(0xFF >> unusedBits);

		var buffer = byteCount <= 256
			? stackalloc byte[byteCount]
			: new byte[byteCount];

		while (true)
		{
			FillBytes(random, buffer);

			buffer[^1] &= mask;

			var value = new BigInteger(buffer, isUnsigned: true, isBigEndian: false);

			if (value < bound)
				return value;
		}
	}

	/// <summary>Draws a sample using the supplied random source.</summary>
	public static TInteger Sample<TInteger>(IRandom random, TInteger minimum, TInteger maximum) where TInteger : IBinaryInteger<TInteger>
	{
		MathArgumentException.ThrowIfGreaterThan(minimum, maximum);

		var lower = BigInteger.CreateChecked(minimum);
		var upper = BigInteger.CreateChecked(maximum);

		var size = upper - lower + BigInteger.One;

		return Sample<TInteger>(random, lower, size);
	}

	/// <summary>Draws a sample using the supplied random source.</summary>
	internal static TInteger Sample<TInteger>(IRandom random, BigInteger lower, BigInteger size) where TInteger : IBinaryInteger<TInteger>
		=> TInteger.CreateChecked(lower + NextBelow(random, size));

	private static void FillBytes(IRandom random, Span<byte> destination)
	{
		while (destination.Length >= 8)
		{
			BinaryPrimitives.WriteUInt64LittleEndian(destination, random.NextUInt64());
			destination = destination[8..];
		}

		if (destination.IsEmpty)
			return;

		var remaining = random.NextUInt64();

		for (var i = 0; i < destination.Length; i++)
		{
			destination[i] = (byte)(remaining & 0xFF);
			remaining >>= 8;
		}
	}

	#endregion
}
