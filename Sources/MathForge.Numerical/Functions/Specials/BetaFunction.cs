using JetBrains.Annotations;
using MathForge.Numerics.Exceptions;

namespace MathForge.Functions.Specials;

public class BetaFunction
{
	[Pure]
	public static double Calculate(double a, double b)
	{
		MathArgumentException.ThrowIfLessThanOrEqual(a, 0);
		MathArgumentException.ThrowIfLessThanOrEqual(b, 0);

		return Math.Exp(LogGammaFunction.Calculate(a) + LogGammaFunction.Calculate(b) - LogGammaFunction.Calculate(a + b));
	}
}