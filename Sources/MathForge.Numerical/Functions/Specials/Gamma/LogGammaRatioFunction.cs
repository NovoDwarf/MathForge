using System.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerical.Functions.Specials.Gamma;

public static class LogGammaRatioFunction
{
	public static T Calculate<T>(T x, T a) where T : IFloatingPointIeee754<T>
	{
		return T.CreateSaturating(Calculate(double.CreateChecked(x), double.CreateChecked(a)));
	}
	
	public static double Calculate(double x, double a)
	{
		MathArgumentException.ThrowIfNotFinite(a);
		MathArgumentException.ThrowIfNotFinite(x);
		MathArgumentException.ThrowIfNegativeOrZero(x);
		MathArgumentException.ThrowIfNegative(a);

		switch (a)
		{
			case 0.0: return 0.0;
			case 1.0: return Math.Log(x);
		}

		if (!(x < 16.0))
			return CalculateCore(x, a);
		
		var correction = 0.0;

		while (x < 16.0)
		{
			correction -= double.LogP1(a / x);
            x++;
		}

		return CalculateCore(x, a) + correction;

	}
	
	private static double CalculateCore(double x, double a)
	{
		var ratio = a / x;
		var logRatio = double.LogP1(ratio);
		
		var y = x + a;
		var leading = a * Math.Log(x) + a * logRatio + x * Log1pMinusX(ratio) - 0.5 * logRatio;

		return leading + StirlingCorrection(y) - StirlingCorrection(x);
	}

	private static double Log1pMinusX(double x)
	{
		if (Math.Abs(x) >= 0.01)
			return double.LogP1(x) - x;

		var term = -x * x / 2.0;
		var sum = term;

		for (var n = 3; n <= 20; n++)
		{
			term *= -x * (n - 1.0) / n;
			sum += term;

			if (Math.Abs(term) <= Math.Abs(sum) * 1e-16)
				break;
		}

		return sum;
	}

	private static double StirlingCorrection(double x)
	{
		var inverse = 1.0 / x;
		var square = inverse * inverse;

		var result = -1.0 / 1680.0;

		result = Math.FusedMultiplyAdd(result, square, 1.0 / 1260.0);
		result = Math.FusedMultiplyAdd(result, square, -1.0 / 360.0);
		result = Math.FusedMultiplyAdd(result, square, 1.0 / 12.0);

		return inverse * result;
	}
}