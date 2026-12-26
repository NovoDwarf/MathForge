using System.Numerics;

namespace MathForge.Numerical.NumberTheory;

/// <summary>Finds the greatest common divisor by Euclidean reduction.</summary>
public static class GreatestCommonDivisor
{
	/// <summary>Finds the greatest common divisor by Euclidean reduction.</summary>
	/// <typeparam name="T">Numeric representation used for the calculation.</typeparam>
	[Pure]
	public static T Calculate<T>(T a, T b) where T : IBinaryInteger<T>
	{
		while (b != T.Zero)
			(a, b) = (b, a % b);

		return T.Abs(a);
	}
}