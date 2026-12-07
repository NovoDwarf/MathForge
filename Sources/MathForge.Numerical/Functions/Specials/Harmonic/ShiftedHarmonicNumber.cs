using MathForge.Numerical.Summation;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerical.Functions.Specials.Harmonic;

public static class ShiftedHarmonicNumber
{
	public static double Calculate(int n, double s, double q)
	{
		return Math.Exp(LogCalculate(n, s, q));
	}

	public static double LogCalculate(int n, double s, double q)
	{
		MathArgumentException.ThrowIfNegative(n);
		
		MathArgumentException.ThrowIfNotFinite(s);
		MathArgumentException.ThrowIfNotFinite(q);
		
		MathArgumentException.ThrowIfNegativeOrZero(q);

		if (n == 0)
			return double.NegativeInfinity;

		if (s == 0.0)
			return Math.Log(n);

		var shift = 1.0 + q;

		var anchor = s >= 0.0
			? shift
			: shift + (n - 1.0);

		var sum = new CompensatedSum<double>();

		for (var i = 0; i < n; i++)
		{
			var relative = s >= 0.0
				? i / anchor
				: (i - (n - 1.0)) / anchor;

			var logRatio = relative > -1.0
				? double.LogP1(relative)
				: Math.Log(shift + i) - Math.Log(anchor);

			sum.Add(Math.Exp(-s * logRatio));
		}

		return Math.Log(sum.Value) - s * Math.Log(anchor);
	}
}