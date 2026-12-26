using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Constants;

namespace MathForge.Numerical.SpecialFunctions.Gamma;

/// <summary>
/// Evaluates the digamma function, the logarithmic derivative
/// of the gamma function.
/// </summary>
public static class DigammaFunction
{
	/// <summary>
	/// Calculates the digamma function of the specified argument.
	/// </summary>
	[Pure]
	public static T Calculate<T>(T x) where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (T.IsPositiveInfinity(x))
			return T.PositiveInfinity;

		if (T.IsNegativeInfinity(x))
			return T.NaN;

		if (T.IsZero(x))
			return T.CopySign(T.PositiveInfinity, -x);

		if (NumericUtils.LessThan(x, T.Zero))
		{
			if (T.IsInteger(x))
				return T.NaN;

			return Calculate(T.One - x) - T.Pi / T.TanPi(x);
		}

		var result = T.Zero;

		while (NumericUtils.LessThan(x, Constants<T>.AsymptoticThreshold))
		{
			result -= T.One / x;
			x += T.One;
		}

		var inverse = T.One / x;
		var square = inverse * inverse;

		var polynomial = Constants<T>.C6;

		polynomial = T.FusedMultiplyAdd(polynomial, square, Constants<T>.C5);
		polynomial = T.FusedMultiplyAdd(polynomial, square, Constants<T>.C4);
		polynomial = T.FusedMultiplyAdd(polynomial, square, Constants<T>.C3);
		polynomial = T.FusedMultiplyAdd(polynomial, square, Constants<T>.C2);
		polynomial = T.FusedMultiplyAdd(polynomial, square, Constants<T>.C1);

		var correction = square * polynomial;

		return result + T.Log(x) - Fractions<T>.Half * inverse + correction;
	}

	/// <summary>
	/// Contains type-specific coefficients of the digamma
	/// asymptotic expansion.
	/// </summary>
	private static class Constants<T> where T : IFloatingPointIeee754<T>
	{
		/// <summary>The minimum argument for the asymptotic expansion.</summary>
		public static readonly T AsymptoticThreshold = T.CreateChecked(16);

		/// <summary>The first asymptotic coefficient (-1/12).</summary>
		public static readonly T C1 = T.CreateChecked(-1.0 / 12.0);

		/// <summary>The second asymptotic coefficient (1/120).</summary>
		public static readonly T C2 = T.CreateChecked(1.0 / 120.0);

		/// <summary>The third asymptotic coefficient (-1/252).</summary>
		public static readonly T C3 = T.CreateChecked(-1.0 / 252.0);

		/// <summary>The fourth asymptotic coefficient (1/240).</summary>
		public static readonly T C4 = T.CreateChecked(1.0 / 240.0);

		/// <summary>The fifth asymptotic coefficient (-1/132).</summary>
		public static readonly T C5 = T.CreateChecked(-1.0 / 132.0);

		/// <summary>The sixth asymptotic coefficient (691/32760).</summary>
		public static readonly T C6 = T.CreateChecked(691.0 / 32760.0);
	}
}