using System.Numerics;
using MathForge.Numerical.SpecialFunctions.Gamma;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerical.SpecialFunctions.Beta;

/// <summary>Evaluates ratios of beta functions in logarithmic form.</summary>
public static class LogBetaRatioFunction
{
	/// <summary>
	/// Calculates log(B(a + shift, b) / B(a, b)).
	/// </summary>
	[Pure]
	public static T Calculate<T>(T a, T b, T shift) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNotFinite(b);
		MathGuard.ThrowIfNegativeOrZero(b);

		return LogGammaRatioFunction.Calculate(a, shift) - LogGammaRatioFunction.Calculate(a + b, shift);
	}
}