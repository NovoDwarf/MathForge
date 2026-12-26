using System.Numerics;
using MathForge.Numerical.SpecialFunctions.Gamma;
using MathForge.Numerics.Constants;

namespace MathForge.Numerical.SpecialFunctions.Error.Internals;

/// <summary>
/// Evaluates the error function using the regularized
/// incomplete gamma function.
/// </summary>
public static class ErrorRegularizedGamma
{
	/// <summary>Evaluates error functions through the regularized incomplete gamma function.</summary>
	/// <typeparam name="T">Numeric representation used for the calculation.</typeparam>
	[Pure]
	public static T Calculate<T>(T x) where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (T.IsZero(x))
			return x;

		var squared = x * x;
		var result = RegularizedGamma.P(Fractions<T>.Half, squared);

		return T.CopySign(result, x);
	}
}