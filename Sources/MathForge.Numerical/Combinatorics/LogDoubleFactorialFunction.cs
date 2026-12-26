using System.Numerics;
using MathForge.Intervals;
using MathForge.Numerical.SpecialFunctions.Gamma;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerical.Combinatorics;

/// <summary>Computes the natural logarithm of a double factorial.</summary>
public static class LogDoubleFactorialFunction
{
	private static readonly double LogTwo = Math.Log(2.0);
	private static readonly double HalfLogPi = 0.5 * Math.Log(Math.PI);
	
	/// <summary>Computes the natural logarithm of a double factorial.</summary>
	/// <typeparam name="T">Numeric representation used for the calculation.</typeparam>
	public static T Calculate<T>(int n) where T : IFloatingPointIeee754<T> 
		=> T.CreateSaturating(Calculate(n));

	/// <summary>Computes the natural logarithm of a double factorial.</summary>
	public static double Calculate(int n)
	{
		MathGuard.ThrowIfNotInRange(n, Interval.Closed(-1, int.MaxValue));

		if (n <= 1)
			return 0.0;

		if ((n & 1) == 0)
		{
			var k = n * 0.5;

			return k * LogTwo + LogGammaFunction.Calculate(k + 1.0);
		}

		var half = (n + 1.0) * 0.5;

		return half * LogTwo + LogGammaFunction.Calculate(half + 0.5) - HalfLogPi;
	}
}