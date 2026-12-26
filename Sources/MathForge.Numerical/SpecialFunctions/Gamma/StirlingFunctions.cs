using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerical.SpecialFunctions.Gamma;

/// <summary>
/// Provides correction functions for Stirling's approximation.
/// </summary>
public static class StirlingFunctions
{
	/// <summary>
	/// Calculates the logarithmic error of Stirling's approximation.
	/// </summary>
	[Pure]
	public static T Error<T>(T x) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNotFinite(x);
		MathGuard.ThrowIfNegativeOrZero(x);

		if (NumericUtils.LessThan(x, Constants<T>.AsymptoticThreshold))
		{
			return LogGammaFunction.Calculate(x + T.One)
			       - (x + Fractions<T>.Half) * T.Log(x)
			       + x
			       - Maths<T>.LnSqrtTau;
		}

		return LogCorrection(x);
	}

	/// <summary>
	/// Calculates the logarithmic correction term of Stirling's
	/// approximation using an asymptotic expansion.
	/// </summary>
	/// <remarks>
	/// Intended for sufficiently large positive arguments.
	/// </remarks>
	[Pure]
	public static T LogCorrection<T>(T x) where T : IFloatingPointIeee754<T>
	{
		var inverse = T.One / x;
		var square = inverse * inverse;

		var polynomial = Constants<T>.C5;

		polynomial = T.FusedMultiplyAdd(polynomial, square, Constants<T>.C4);
		polynomial = T.FusedMultiplyAdd(polynomial, square, Constants<T>.C3);
		polynomial = T.FusedMultiplyAdd(polynomial, square, Constants<T>.C2);
		polynomial = T.FusedMultiplyAdd(polynomial, square, Constants<T>.C1);

		return inverse * polynomial;
	}
	
	/// <summary>
	/// Contains type-specific coefficients of Stirling's expansion.
	/// </summary>
	private static class Constants<T> where T : IFloatingPointIeee754<T>
	{
		/// <summary>The minimum argument for the asymptotic expansion.</summary>
		public static readonly T AsymptoticThreshold = T.CreateChecked(16);

		/// <summary>The first Stirling coefficient (1/12).</summary>
		public static readonly T C1 = T.CreateChecked(1.0 / 12.0);

		/// <summary>The second Stirling coefficient (-1/360).</summary>
		public static readonly T C2 = T.CreateChecked(-1.0 / 360.0);

		/// <summary>The third Stirling coefficient (1/1260).</summary>
		public static readonly T C3 = T.CreateChecked(1.0 / 1260.0);

		/// <summary>The fourth Stirling coefficient (-1/1680).</summary>
		public static readonly T C4 = T.CreateChecked(-1.0 / 1680.0);

		/// <summary>The fifth Stirling coefficient (1/1188).</summary>
		public static readonly T C5 = T.CreateChecked(1.0 / 1188.0);
	}
}