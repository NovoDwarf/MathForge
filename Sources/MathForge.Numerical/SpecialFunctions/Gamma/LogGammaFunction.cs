using System.Numerics;
using MathForge.Numerical.Functions.Special.Gamma.Internals;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerical.Functions.Special.Gamma;

/// <summary>
/// Evaluates the natural logarithm of the gamma function.
/// </summary>
public static class LogGammaFunction
{
	/// <summary>
	/// Calculates the natural logarithm of the gamma function
	/// using the specified algorithm.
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
			GammaAlgorithm.Auto => GammaLanczos.LogCalculate(x),
			GammaAlgorithm.Lanczos => GammaLanczos.LogCalculate(x),
			GammaAlgorithm.NumericalRecipes => GammaNumericalRecipes.LogCalculate(x),
			_ => throw new ArgumentOutOfRangeException(nameof(algorithm))
		};
	}
}