using System.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerics.Integers;

public static class IntegerPower
{
	public static T Calculate<T>(T value, int exponent) where T : INumber<T>
	{
		MathArgumentException.ThrowIfNegative(exponent);

		var result = T.One;

		while (exponent > 0)
		{
			if ((exponent & 1) != 0)
				result *= value;

			exponent >>= 1;

			if (exponent > 0)
				value *= value;
		}

		return result;
	}
}