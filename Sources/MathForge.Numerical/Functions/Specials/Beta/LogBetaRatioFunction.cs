using System.Numerics;
using MathForge.Numerical.Functions.Specials.Gamma;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerical.Functions.Specials.Beta;

public static class LogBetaRatioFunction
{
	/// <summary>
	/// Calculates log(B(a + shift, b) / B(a, b)).
	/// </summary>
	[Pure]
	public static T Calculate<T>(T a, T b, T shift) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(b);
		MathArgumentException.ThrowIfNegativeOrZero(b);

		return LogGammaRatioFunction.Calculate(a, shift) - LogGammaRatioFunction.Calculate(a + b, shift);
	}
}