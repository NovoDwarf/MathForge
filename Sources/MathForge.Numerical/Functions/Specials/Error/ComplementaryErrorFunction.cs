using System.Numerics;
using MathForge.Numerical.Functions.Specials.Gamma;

namespace MathForge.Numerical.Functions.Specials.Error;

public static class ComplementaryErrorFunction
{
	public static T Calculate<T>(T x) where T : IFloatingPointIeee754<T>
	{
		return T.CreateChecked(Calculate(double.CreateChecked(x)));
	}
	
	public static double Calculate(double x)
	{
		if (double.IsNaN(x))
			return double.NaN;

		if (double.IsPositiveInfinity(x))
			return 0.0;

		if (double.IsNegativeInfinity(x))
			return 2.0;

		if (x == 0.0)
			return 1.0;

		var squared = x * x;

		var result = RegularizedGamma.Q(0.5, squared);

		return x < 0.0
			? 2.0 - result
			: result;
	}
}