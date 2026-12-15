using System.Numerics;

namespace MathForge.Numerical.Functions.Specials.Error.Internals;

/// <summary>
/// Evaluates the error function using the Abramowitz–Stegun approximation.
/// </summary>
/// <remarks>
/// Abramowitz and Stegun, Handbook of Mathematical Functions,
/// page 299, formula 7.1.26.
/// The original approximation has a maximum absolute error of 1.5e-7.
/// </remarks>
public static class ErrorAbramowitzStegun
{
	/// <summary>
	/// Calculates the error function of the specified argument.
	/// </summary>
	[Pure]
	public static T Calculate<T>(T x) where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (T.IsZero(x))
			return x;

		if (T.IsInfinity(x))
			return T.CopySign(T.One, x);

		var absolute = T.Abs(x);
		var t = T.One / T.FusedMultiplyAdd(Constants<T>.P, absolute, T.One);
		var polynomial = Constants<T>.A5;

		polynomial = T.FusedMultiplyAdd(polynomial, t, Constants<T>.A4);
		polynomial = T.FusedMultiplyAdd(polynomial, t, Constants<T>.A3);
		polynomial = T.FusedMultiplyAdd(polynomial, t, Constants<T>.A2);
		polynomial = T.FusedMultiplyAdd(polynomial, t, Constants<T>.A1);

		var result = T.One - polynomial * t * T.Exp(-absolute * absolute);

		return T.CopySign(T.Clamp(result, T.Zero, T.One), x);
	}

	/// <summary>
	/// Contains type-specific approximation coefficients.
	/// </summary>
	private static class Constants<T> where T : IFloatingPointIeee754<T>
	{
		public static readonly T A1 = T.CreateChecked(0.254829592);
		public static readonly T A2 = T.CreateChecked(-0.284496736);
		public static readonly T A3 = T.CreateChecked(1.421413741);
		public static readonly T A4 = T.CreateChecked(-1.453152027);
		public static readonly T A5 = T.CreateChecked(1.061405429);

		public static readonly T P = T.CreateChecked(0.3275911);
	}
}