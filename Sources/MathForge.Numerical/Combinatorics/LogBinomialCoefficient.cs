using System.Numerics;
using MathForge.Numerical.SpecialFunctions.Gamma;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Summation;

namespace MathForge.Numerical.Combinatorics;

/// <summary>Evaluates the natural logarithm of the number of ways to choose a subset.</summary>
public static class LogBinomialCoefficient
{
	private const int DirectThreshold = 128;

	/// <summary>Evaluates the natural logarithm of the number of ways to choose a subset.</summary>
	/// <typeparam name="T">Numeric representation used for the calculation.</typeparam>
	public static T Calculate<T>(long n, long k) where T : IFloatingPointIeee754<T> 
		=> T.CreateSaturating(Calculate(n, k));

	/// <summary>Evaluates the natural logarithm of the number of ways to choose a subset.</summary>
	public static double Calculate(long n, long k)
	{
		MathGuard.ThrowIfNegative(n);

		if (k < 0 || k > n)
			return double.NegativeInfinity;

		if (k == 0 || k == n)
			return 0.0;

		k = Math.Min(k, n - k);

		if (k <= DirectThreshold)
			return CalculateProduct(n, k);

		var x = (double)n;
		var y = (double)k;
		var z = (double)(n - k);

		var ratio = y / x;
		var entropy = -y * Math.Log(ratio) -z * double.LogP1(-ratio);
		var correction = StirlingFunctions.Error(x) - StirlingFunctions.Error(y) - StirlingFunctions.Error(z);

		return entropy + 0.5 * (Math.Log(x) - Math.Log(y) - Math.Log(z) - Maths<double>.LnTau) + correction;
	}

	private static double CalculateProduct(long n, long k)
	{
		var sum = new CompensatedSum<double>();

		for (var i = 1L; i <= k; i++) 
			sum.Add(double.LogP1((double)(n - k) / i));

		return sum.Value;
	}
}