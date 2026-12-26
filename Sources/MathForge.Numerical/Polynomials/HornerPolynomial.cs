using System.Numerics;

namespace MathForge.Numerical.Polynomials;

/// <summary>Evaluates a polynomial by nested multiplication and addition.</summary>
public static class HornerPolynomial
{
	/// <summary>Evaluates the polynomial at the given argument using Horner’s rule.</summary>
	/// <typeparam name="T">Numeric representation used for the calculation.</typeparam>
	public static T Evaluate<T>(ReadOnlySpan<T> coefficients, T x) where T : IFloatingPointIeee754<T>
	{
		var result = T.Zero;

		for (var i = coefficients.Length - 1; i >= 0; i--) 
			result = T.FusedMultiplyAdd(result, x, coefficients[i]);

		return result;
	}

	/// <summary>Evaluates the polynomial at the given argument using Horner’s rule.</summary>
	/// <typeparam name="TCoefficient">Numeric representation of the coefficients.</typeparam>
	/// <typeparam name="T">Numeric representation used for the calculation.</typeparam>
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