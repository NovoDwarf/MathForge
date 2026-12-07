using JetBrains.Annotations;
using MathForge.Numerical.Functions.Specials.Gamma;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerical.Functions.Specials.Beta;

public class BetaFunction
{
	[Pure]
	public static double Calculate(double a, double b)
	{
		MathArgumentException.ThrowIfNegativeOrZero(a);
		MathArgumentException.ThrowIfNegativeOrZero(b);

		return Math.Exp(LogGammaFunction.Calculate(a) + LogGammaFunction.Calculate(b) - LogGammaFunction.Calculate(a + b));
	}
}