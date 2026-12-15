using System.Numerics;
using MathForge.Intervals;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerical.Functions.Specials.Error.Internals;

/// <summary>
/// Evaluates the inverse error function using the Winitzki approximation.
/// </summary>
internal static class ErrorInverseWinitzki
{
	/// <summary>
	/// Calculates the inverse error function for an argument
	/// in the interval [-1, 1].
	/// </summary>
	[Pure]
	public static T Calculate<T>(T y) where T : IFloatingPointIeee754<T>
	{
		if (T.IsNaN(y))
			return T.NaN;

		MathArgumentException.ThrowIfNotInRange(y, Interval.Closed(-T.One, T.One));

		if (T.IsZero(y))
			return y;

		var absolute = T.Abs(y);

		if (absolute == T.One)
			return T.CopySign(T.PositiveInfinity, y);

		var squared = absolute * absolute;

		// Avoids underflow for arguments close to zero.
		if (squared == T.Zero)
			return y * Constants<T>.LinearFactor;

		var logarithm = squared <= Fractions<T>.Half
			? T.LogP1(-squared)
			: T.LogP1(-absolute) + T.LogP1(absolute);

		var inner = Constants<T>.Factor + Fractions<T>.Half * logarithm;
		var correction = -logarithm / Constants<T>.A;
		var root = T.Sqrt(T.FusedMultiplyAdd(inner, inner, correction));

		var result = inner >= T.Zero
			? correction / (root + inner)
			: root - inner;

		return T.CopySign(T.Sqrt(result), y);
	}

	/// <summary>
	/// Contains type-specific approximation constants.
	/// </summary>
	private static class Constants<T> where T : IFloatingPointIeee754<T>
	{
		/// <summary>The Winitzki approximation parameter.</summary>
		public static readonly T A = T.CreateChecked(0.147);

		/// <summary>The constant factor (2 / πa).</summary>
		public static readonly T Factor = Numbers<T>.Two / (T.Pi * A);

		/// <summary>The linear approximation factor (√π / 2).</summary>
		public static readonly T LinearFactor = Maths<T>.SqrtPi * Fractions<T>.Half;
	}
}