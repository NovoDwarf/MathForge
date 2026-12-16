using System.Numerics;
using MathForge.Numerics.Constants;

namespace MathForge.Numerics.Integers;

/// <summary>Represents an integer as a signed significand and a binary exponent.</summary>
internal readonly record struct ScaledInteger<T>(T Mantissa, long Exponent) where T : IFloatingPointIeee754<T>
{
	public static ScaledInteger<T> Create(BigInteger value)
	{
		if (value.IsZero)
			return new ScaledInteger<T>(T.Zero, 0);

		var absolute = BigInteger.Abs(value);
		var shift = Math.Max(0L, absolute.GetBitLength() - Floats<T>.SignificandBits - 1);
		var leading = absolute >> checked((int)shift);
		
		if (shift > 0 && (leading << (int)shift) != absolute)
			leading |= BigInteger.One;

		var mantissa = T.CreateChecked(leading);
		
		return new ScaledInteger<T>(value.Sign < 0 ? -mantissa : mantissa, shift);
	}
}
