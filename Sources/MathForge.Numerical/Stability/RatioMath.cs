using System.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerical.Stability;

/// <summary>
/// Provides numerically stable ratio calculations.
/// </summary>
public static class RatioMath
{
	/// <summary>
	/// Calculates the ratio of a non-negative value to the sum
	/// of two non-negative values without overflowing the sum.
	/// </summary>
	public static T FractionOfSum<T>(T a, T b) where T : IFloatingPointIeee754<T>
	{
		if (!T.IsFinite(a) || !T.IsFinite(b) || a < T.Zero || b < T.Zero)
			return T.NaN;

		if (a >= b)
			return T.One / (T.One + b / a);

		var ratio = a / b;

		return ratio / (T.One + ratio);
	}
	
	/// <summary>
	/// Calculates the logarithm of the fraction a / (a + b).
	/// </summary>
	[Pure]
	public static T LogFractionOfSum<T>(T a, T b) where T : IFloatingPointIeee754<T>
	{
		MathArgumentException.ThrowIfNotFinite(a);
		MathArgumentException.ThrowIfNotFinite(b);

		MathArgumentException.ThrowIfNegative(a);
		MathArgumentException.ThrowIfNegative(b);

		if (a == T.Zero)
			return b == T.Zero ? T.NaN : T.NegativeInfinity;

		if (b == T.Zero)
			return T.Zero;

		if (a >= b)
			return -T.LogP1(b / a);

		return T.Log(a) - T.Log(b) - T.LogP1(a / b);
	}
	
	/// <summary>
	/// Calculates the reciprocal of the sum of three non-negative
	/// values without overflowing the sum.
	/// </summary>
	public static T ReciprocalSum<T>(T a, T b, T c) where T : IFloatingPointIeee754<T>
	{
		if (!T.IsFinite(a) || !T.IsFinite(b) || !T.IsFinite(c) || a < T.Zero || b < T.Zero || c < T.Zero)
			return T.NaN;

		var maximum = T.Max(a, T.Max(b, c));

		if (maximum == T.Zero)
			return T.PositiveInfinity;

		return T.One / (a / maximum + b / maximum + c / maximum) / maximum;
	}
}