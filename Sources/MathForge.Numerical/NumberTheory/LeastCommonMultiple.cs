using System.Numerics;

namespace MathForge.Numerical.NumberTheory;

/// <summary>Computes the least common multiple of two integers.</summary>
public static class LeastCommonMultiple
{
	/// <summary>Computes the least common multiple of two integers.</summary>
	/// <typeparam name="T">Numeric representation used for the calculation.</typeparam>
	[Pure]
	public static T Calculate<T>(T a, T b) where T : IBinaryInteger<T>
	{
		if (a == T.Zero || b == T.Zero)
			return T.Zero;

		var gcd = GreatestCommonDivisor.Calculate(a, b);

		return T.Abs(checked((a / gcd) * b));
	}
}