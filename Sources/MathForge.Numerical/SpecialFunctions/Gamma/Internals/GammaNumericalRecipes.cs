using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Constants;

namespace MathForge.Numerical.SpecialFunctions.Gamma.Internals;

/// <summary>
/// Evaluates the gamma function using the Lanczos approximation
/// described in Numerical Recipes.
/// </summary>
internal static class GammaNumericalRecipes
{
	/// <summary>
	/// Calculates the gamma function.
	/// </summary>
	[Pure]
	public static T Calculate<T>(T x) where T : IFloatingPointIeee754<T> 
		=> T.Exp(LogCalculate(x));

	/// <summary>
	/// Calculates the natural logarithm of the gamma function.
	/// </summary>
	[Pure]
	public static T LogCalculate<T>(T x) where T : IFloatingPointIeee754<T>
	{
		if (NumericUtils.AreEqual(x, T.One) || NumericUtils.AreEqual(x, Numbers<T>.Two))
			return T.Zero;

		var shifted = x + Constants<T>.Shift;
		var series = Constants<T>.InitialCoefficient;
		var denominator = x + T.One;

		foreach (var coefficient in Constants<T>.Coefficients)
		{
			series += coefficient / denominator;
			denominator += T.One;
		}

		return (x + Fractions<T>.Half) * T.Log(shifted)
		       - shifted
		       + Maths<T>.LnSqrtTau
		       + T.Log(series) 
		       - T.Log(x);
	}

	/// <summary>
	/// Contains type-specific approximation coefficients.
	/// </summary>
	private static class Constants<T>
		where T : IFloatingPointIeee754<T>
	{
		/// <summary>The Lanczos approximation parameter (g = 5).</summary>
		public static readonly T G = Numbers<T>.Five;

		/// <summary>The Lanczos argument shift (g + 1/2).</summary>
		public static readonly T Shift = G + Fractions<T>.Half;

		/// <summary>The initial coefficient of the Lanczos series.</summary>
		public static readonly T InitialCoefficient = T.CreateChecked(1.000000000190015);

		/// <summary>The coefficients of the Lanczos approximation.</summary>
		public static readonly T[] Coefficients =
		[
			T.CreateChecked(76.18009172947146),
			T.CreateChecked(-86.50532032941677),
			T.CreateChecked(24.01409824083091),
			T.CreateChecked(-1.231739572450155),
			T.CreateChecked(0.1208650973866179e-2),
			T.CreateChecked(-0.5395239384953e-5)
		];
	}
}