using System.Numerics;
using MathForge.Numerical.SpecialFunctions.Gamma;
using MathForge.Numerics;
using MathForge.Numerics.Constants;

namespace MathForge.Numerical.SpecialFunctions.Error;

/// <summary>
/// Evaluates the complementary error function (erfc).
/// </summary>
public static class ComplementaryErrorFunction
{
	/// <summary>
	/// Calculates the complementary error function of the specified value.
	/// </summary>
	/// <typeparam name="T">The floating-point numeric type.</typeparam>
	/// <param name="x">The function argument.</param>
	/// <returns>The complementary error function value.</returns>
	[Pure]
	public static T Calculate<T>(T x) where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (T.IsPositiveInfinity(x))
			return T.Zero;

		if (T.IsNegativeInfinity(x))
			return Numbers<T>.Two;

		if (T.IsZero(x))
			return T.One;

		var squared = x * x;

		var result = T.IsPositiveInfinity(squared)
			? T.Zero
			: RegularizedGamma.Q(Fractions<T>.Half, squared);

		return NumericUtils.LessThan(x, T.Zero)
			? Numbers<T>.Two - result
			: result;
	}
}