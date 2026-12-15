using System.Numerics;
using MathForge.Numerical.Functions.Specials.Gamma;
using MathForge.Numerics.Constants;

namespace MathForge.Numerical.Functions.Specials.Error.Internals;

/// <summary>
/// Evaluates the error function using the regularized
/// incomplete gamma function.
/// </summary>
public static class ErrorRegularizedGamma
{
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