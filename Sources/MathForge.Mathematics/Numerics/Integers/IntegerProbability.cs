using System.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerics.Integers;

public static class IntegerProbability
{
	public static BigInteger CeilingProduct<T>(BigInteger size, T probability) where T : IFloatingPointIeee754<T>
	{
        MathGuard.ThrowIfLessThan(size, BigInteger.Zero);

		MathGuard.ThrowIfOutOfRange(!T.IsFinite(probability) || probability < T.Zero || probability > T.One, MathGuardExceptionKind.OutOfRangeDefault, nameof(probability), null);

        if (probability == T.Zero || size.IsZero)
			return BigInteger.Zero;

		if (probability == T.One)
			return size;

		// Exact for the built-in Half, float and double types.
		var value = double.CreateChecked(probability);
		var bits = BitConverter.DoubleToUInt64Bits(value);
		var exponent = (int)((bits >> 52) & 0x7FFUL);
		var significand = bits & 0x000F_FFFF_FFFF_FFFFUL;

		int shift;

		if (exponent == 0)
		{
			shift = 1074;
		}
		else
		{
			significand |= 1UL << 52;
			shift = 1075 - exponent;
		}

		var numerator = size * significand;
		var denominator = BigInteger.One << shift;
		var quotient = BigInteger.DivRem(numerator, denominator, out var remainder);

		return remainder.IsZero
			? quotient
			: quotient + BigInteger.One;
	}
}