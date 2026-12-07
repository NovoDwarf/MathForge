using MathForge.Numerical.Functions.Specials.Gamma;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerical.Functions.Specials.Beta;

public static class LogBetaFunction
{
	public static double Calculate(double a, double b)
	{
		MathArgumentException.ThrowIfNotFinite(a);
		MathArgumentException.ThrowIfNotFinite(b);
		
		MathArgumentException.ThrowIfNegativeOrZero(a);
		MathArgumentException.ThrowIfNegativeOrZero(b);
		
		var minimum = Math.Min(a, b);
		var maximum = Math.Max(a, b);

		return LogGammaFunction.Calculate(minimum) - LogGammaRatioFunction.Calculate(maximum, minimum);
	}
}