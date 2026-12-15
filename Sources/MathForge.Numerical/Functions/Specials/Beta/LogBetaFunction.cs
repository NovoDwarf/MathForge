using System.Numerics;
using MathForge.Numerical.Functions.Specials.Gamma;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerical.Functions.Specials.Beta;

/// <summary>
/// Evaluates the natural logarithm of the beta function.
/// </summary>
public static class LogBetaFunction
{
	/// <summary>
	/// Calculates the natural logarithm of the beta function
	/// for two positive shape parameters.
	/// </summary>
	[Pure]
	public static T Calculate<T>(T a, T b) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(a);
		MathArgumentException.ThrowIfNotFinite(b);

		MathArgumentException.ThrowIfNegativeOrZero(a);
		MathArgumentException.ThrowIfNegativeOrZero(b);

		var minimum = T.Min(a, b);
		var maximum = T.Max(a, b);

		return LogGammaFunction.Calculate(minimum) - LogGammaRatioFunction.Calculate(maximum, minimum);
	}
}