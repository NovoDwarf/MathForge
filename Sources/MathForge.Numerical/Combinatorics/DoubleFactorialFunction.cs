using System.Numerics;
using MathForge.Intervals;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerical.Combinatorics;

/// <summary>Evaluates the product of every second positive integer up to a given index.</summary>
[UsedImplicitly]
public static class DoubleFactorialFunction
{
	/// <summary>Evaluates the product of every second positive integer up to a given index.</summary>
	/// <typeparam name="T">Numeric representation used for the calculation.</typeparam>
	[UsedImplicitly]
	public static T Calculate<T>(int n) where T : IBinaryInteger<T> 
		=> T.CreateChecked(Calculate(n));

	/// <summary>Evaluates the product of every second positive integer up to a given index.</summary>
	public static BigInteger Calculate(int n)
	{
		MathGuard.ThrowIfNotInRange(n, Interval.Closed(-1, int.MaxValue));

		if (n <= 1)
			return BigInteger.One;

		var result = BigInteger.One;

		for (var i = n; i > 1; i -= 2) 
			result *= i;

		return result;
	}
}