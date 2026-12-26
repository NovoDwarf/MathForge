using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Constants;

namespace MathForge.Numerical.SpecialFunctions.Gamma.Internals;

/// <summary>
/// Evaluates the gamma function using the Lanczos approximation.
/// </summary>
internal static class GammaLanczos
{
	/// <summary>
	/// Calculates the gamma function.
	/// </summary>
	[Pure]
	public static T Calculate<T>(T x) where T : IFloatingPointIeee754<T>
	{
		return T.Exp(LogCalculate(x));
	}

	/// <summary>
	/// Calculates the natural logarithm of the gamma function.
	/// </summary>
	[Pure]
	public static T LogCalculate<T>(T x) where T : IFloatingPointIeee754<T>
	{
		if (NumericUtils.AreEqual(x, T.One) || NumericUtils.AreEqual(x, Numbers<T>.Two))
			return T.Zero;

		if (NumericUtils.LessThan(x, Fractions<T>.Half))
			return Maths<T>.LnPi - T.Log(T.SinPi(x)) - LogCalculate(T.One - x);

		x -= T.One;

		var series = Constants<T>.InitialCoefficient;
		var denominator = x + T.One;

		foreach (var coefficient in Constants<T>.Coefficients)
		{
			series += coefficient / denominator;
			denominator += T.One;
		}

		var shifted = x + Constants<T>.Shift;

		return Maths<T>.LnSqrtTau + (x + Fractions<T>.Half) * T.Log(shifted) - shifted + T.Log(series);
	}

	/// <summary>
	/// Contains type-specific Lanczos approximation coefficients.
	/// </summary>
	private static class Constants<T>
		where T : IFloatingPointIeee754<T>
	{
		/// <summary>The Lanczos approximation parameter (g = 7).</summary>
		public static readonly T G = Numbers<T>.Seven;

		/// <summary>The Lanczos argument shift (g + 1/2).</summary>
		public static readonly T Shift = G + Fractions<T>.Half;

		/// <summary>The initial coefficient of the Lanczos series.</summary>
		public static readonly T InitialCoefficient = T.CreateChecked(0.99999999999980993);

		/// <summary>The coefficients of the Lanczos approximation.</summary>
		public static readonly T[] Coefficients =
		[
			T.CreateChecked(676.5203681218851),
			T.CreateChecked(-1259.1392167224028),
			T.CreateChecked(771.32342877765313),
			T.CreateChecked(-176.61502916214059),
			T.CreateChecked(12.507343278686905),
			T.CreateChecked(-0.13857109526572012),
			T.CreateChecked(9.9843695780195716e-6),
			T.CreateChecked(1.5056327351493116e-7)
		];
	}
}