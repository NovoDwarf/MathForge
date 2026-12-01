using MathForge.Numerics.Exceptions;
using JetBrains.Annotations;
namespace MathForge.Functions.Simple;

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