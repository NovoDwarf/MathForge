using System.Numerics;
using MathForge.Numerical.Functions.Specials.Gamma.Internals;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerical.Functions.Specials.Gamma;

/// <summary>
/// Evaluates the gamma function.
/// </summary>
public static class GammaFunction
{
	/// <summary>
	/// Calculates the gamma function using the specified algorithm.
	/// </summary>
	[Pure]
	public static T Calculate<T>(T x, GammaAlgorithm algorithm = GammaAlgorithm.Auto) where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(x))
			return T.NaN;

		MathArgumentException.ThrowIfNegativeOrZero(x);

		if (T.IsPositiveInfinity(x))
			return T.PositiveInfinity;

		return algorithm switch
		{
			GammaAlgorithm.Auto => GammaLanczos.Calculate(x),
			GammaAlgorithm.Lanczos => GammaLanczos.Calculate(x),
			GammaAlgorithm.NumericalRecipes => GammaNumericalRecipes.Calculate(x),
			_ => throw new ArgumentOutOfRangeException(nameof(algorithm))
		};
	}
}