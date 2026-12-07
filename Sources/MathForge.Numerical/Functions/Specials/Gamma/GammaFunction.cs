using JetBrains.Annotations;
using MathForge.Numerical.Functions.Specials.Gamma.Internals;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerical.Functions.Specials.Gamma;

public static class GammaFunction
{
	[Pure]
	public static double Calculate(double x, GammaAlgorithm algorithm = GammaAlgorithm.Lanczos)
	{
		MathArgumentException.ThrowIfNegativeOrZero(x);

		return algorithm switch
		{
			GammaAlgorithm.Lanczos => GammaLanczos.Calculate(x),
			GammaAlgorithm.NumericalRecipes => GammaNumericalRecipes.Calculate(x),
			_ => throw new ArgumentOutOfRangeException(nameof(algorithm))
		};
	}
}