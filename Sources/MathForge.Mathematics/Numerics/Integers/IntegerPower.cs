using System.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerics.Integers;

/// <summary>Computes powers with an integer exponent.</summary>
public static class IntegerPower
{
	/// <summary>Computes powers with an integer exponent.</summary>
	/// <typeparam name="T">Numeric type of the components.</typeparam>
	public static T Calculate<T>(T value, int exponent) where T : INumber<T>
	{
		MathGuard.ThrowIfNegative(exponent);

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