using System.Numerics;
using MathForge.Intervals;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerical.Functions.Combinatorics;

public static class DoubleFactorialFunction
{
	public static T Calculate<T>(int n) where T : IBinaryInteger<T> 
		=> T.CreateChecked(Calculate(n));

	public static BigInteger Calculate(int n)
	{
		MathArgumentException.ThrowIfNotInRange(n, Interval.Closed(-1, int.MaxValue));

		if (n <= 1)
			return BigInteger.One;

		var result = BigInteger.One;

		for (var i = n; i > 1; i -= 2) 
			result *= i;

		return result;
	}
}