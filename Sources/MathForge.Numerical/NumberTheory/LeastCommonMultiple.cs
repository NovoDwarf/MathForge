using System.Numerics;
using JetBrains.Annotations;

namespace MathForge.Numerical.NumberTheory;

public static class LeastCommonMultiple
{
	[Pure]
	public static T Calculate<T>(T a, T b) where T : IBinaryInteger<T>
	{
		if (a == T.Zero || b == T.Zero)
			return T.Zero;

		var gcd = GreatestCommonDivisor.Calculate(a, b);

		return T.Abs(checked((a / gcd) * b));
	}
}