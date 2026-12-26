using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Numerical.SpecialFunctions.Gamma;

/// <summary>
/// Evaluates the natural logarithm of the ratio of two gamma functions.
/// </summary>
/// <remarks>
/// Calculates log(Gamma(x + a) / Gamma(x)) without directly
/// evaluating either gamma function.
/// </remarks>
public static class LogGammaRatioFunction
{
	/// <summary>
	/// Calculates the logarithmic gamma ratio for a positive
	/// argument and a non-negative increment.
	/// </summary>
	[Pure]
	public static T Calculate<T>(T x, T a) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNotFinite(x);
		MathGuard.ThrowIfNotFinite(a);

		MathGuard.ThrowIfNegativeOrZero(x);
		MathGuard.ThrowIfNegative(a);

		if (T.IsZero(a))
			return T.Zero;

		if (NumericUtils.AreEqual(a, T.One))
			return T.Log(x);

		var correction = T.Zero;

		while (NumericUtils.LessThan(x, Constants<T>.AsymptoticThreshold))
		{
			correction -= T.LogP1(a / x);
			x += T.One;
		}

		return CalculateCore(x, a) + correction;
	}

	/// <summary>
	/// Evaluates the logarithmic gamma ratio using
	/// Stirling's asymptotic expansion.
	/// </summary>
	private static T CalculateCore<T>(T x, T a) where T : IFloatingPointIeee754<T>
	{
		var ratio = a / x;
		var logRatio = T.LogP1(ratio);

		var y = x + a;

		var leading =
			a * T.Log(x)
			+ a * logRatio
			+ x * LogMath.LogP1MinusX(ratio)
			- Fractions<T>.Half * logRatio;

		return leading + StirlingFunctions.LogCorrection(y) - StirlingFunctions.LogCorrection(x);
	}

	/// <summary>
	/// Contains type-specific numerical constants.
	/// </summary>
	private static class Constants<T> where T : IFloatingPointIeee754<T>
	{
		/// <summary>The minimum argument for the asymptotic expansion.</summary>
		public static readonly T AsymptoticThreshold = T.CreateChecked(16);
	}
}