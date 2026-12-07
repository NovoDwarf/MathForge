using System.Numerics;
using MathForge.Numerical.Functions.Specials.Gamma;
using MathForge.Numerical.Summation;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerical.Functions.Combinatorics;

public static class LogBinomialCoefficient
{
	private const int DirectThreshold = 128;

	public static T Calculate<T>(long n, long k) where T : IFloatingPointIeee754<T>
	{
		return T.CreateSaturating(Calculate(n, k));
	}

	public static double Calculate(long n, long k)
	{
		MathArgumentException.ThrowIfNegative(n);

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

		return entropy + 0.5 * (Math.Log(x) - Math.Log(y) - Math.Log(z) - MathC.LogTwoPi) + correction;
	}

	private static double CalculateProduct(long n, long k)
	{
		var sum = new CompensatedSum<double>();

		for (var i = 1L; i <= k; i++) 
			sum.Add(double.LogP1((double)(n - k) / i));

		return sum.Value;
	}
}