using System.Numerics;
using JetBrains.Annotations;

namespace MathForge.Numerical.NumberTheory;

public static class GreatestCommonDivisor
{
	[Pure]
	public static T Calculate<T>(T a, T b) where T : IBinaryInteger<T>
	{
		while (b != T.Zero)
			(a, b) = (b, a % b);

		return T.Abs(a);
	}
}