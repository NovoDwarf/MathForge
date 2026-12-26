using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerical.Series.Summation;

/// <summary>
/// Evaluates scaled inverse powers and their Euler-Maclaurin sums.
/// </summary>
public static class PowerSeriesSummation<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>
	/// Evaluates (x / anchor) raised to the power -s.
	/// </summary>
	[Pure]
	public static T ScaledPower(T x, T anchor, T s)
	{
		var relative = (x - anchor) / anchor;

		var logRatio = NumericUtils.GreaterThan(relative, -T.One)
			? T.LogP1(relative)
			: T.Log(x) - T.Log(anchor);

		return T.Exp(-s * logRatio);
	}

	/// <summary>
	/// Evaluates the specified derivative of the scaled power.
	/// </summary>
	[Pure]
	public static T ScaledDerivative(T x, T anchor, T s, int order)
	{
		MathGuard.ThrowIfNegative(order);

		var result = ScaledPower(x, anchor, s);

		for (var i = 0; i < order; i++)
			result *= -(s + T.CreateChecked(i)) / x;

		return result;
	}

	/// <summary>
	/// Integrates the scaled power from a to b.
	/// </summary>
	[Pure]
	public static T ScaledIntegral(T a, T b, T anchor, T s)
	{
		var fa = ScaledPower(a, anchor, s);
		var fb = ScaledPower(b, anchor, s);

		var exponent = T.One - s;
		var logRatio = T.LogP1((b - a) / a);

		return exponent switch
		{
			_ when NumericUtils.AreEqual(exponent, T.Zero) => a * fa * logRatio,
			_ when NumericUtils.GreaterThan(exponent, T.Zero) => b * fb * (-T.ExpM1(-exponent * logRatio)) / exponent,
			_ => a * fa * T.ExpM1(exponent * logRatio) / exponent
		};
	}

	/// <summary>
	/// Approximates the sum of scaled powers from a through b.
	/// </summary>
	[Pure]
	public static T FiniteSum(T a, T b, T anchor, T s, int correctionTerms = 6)
	{
		return EulerMaclaurinSummation.Calculate(
			a,
			b,
			x => ScaledPower(x, anchor, s),
			(lower, upper) => ScaledIntegral(lower, upper, anchor, s),
			(x, order) => ScaledDerivative(x, anchor, s, order), 
			correctionTerms);
	}
}
