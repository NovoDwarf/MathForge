using JetBrains.Annotations;
using MathForge.Functions.Internals.Gamma;
using MathForge.Numerics.Exceptions;

namespace MathForge.Functions.Specials;

public static class GammaFunction
{
	[Pure]
	public static double Calculate(double x, GammaAlgorithm algorithm = GammaAlgorithm.Lanczos)
	{
		MathArgumentException.ThrowIfLessThanOrEqual(x, 0);

		return algorithm switch
		{
			GammaAlgorithm.Lanczos => GammaLanczos.Calculate(x),
			GammaAlgorithm.NumericalRecipes => GammaNumericalRecipes.Calculate(x),
			_ => throw new ArgumentOutOfRangeException(nameof(algorithm))
		};
	}
}