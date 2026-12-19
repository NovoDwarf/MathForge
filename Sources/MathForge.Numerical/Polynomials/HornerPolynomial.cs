using System.Numerics;

namespace MathForge.Numerical.Polynomials;

public static class HornerPolynomial
{
	public static T Evaluate<T>(ReadOnlySpan<T> coefficients, T x) where T : IFloatingPointIeee754<T>
	{
		var result = T.Zero;

		for (var i = coefficients.Length - 1; i >= 0; i--) 
			result = T.FusedMultiplyAdd(result, x, coefficients[i]);

		return result;
	}

	public static T Evaluate<TCoefficient, T>(ReadOnlySpan<TCoefficient> coefficients, T x)
		where TCoefficient : INumberBase<TCoefficient>
		where T : IFloatingPointIeee754<T>
	{
		var result = T.Zero;

		for (var i = coefficients.Length - 1; i >= 0; i--) 
			result = T.FusedMultiplyAdd(result, x, T.CreateSaturating(coefficients[i]));

		return result;
	}
}