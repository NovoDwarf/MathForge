using MathForge.Numerics.Comparers;

namespace MathForge.Numerics.Scalars;

/// <summary>Compares double-precision values using the shared floating-point tolerances.</summary>
public static class DoubleUtils
{
	/// <summary>Default absolute tolerance for double-precision comparisons.</summary>
	public const double AbsTol = FloatingPointComparer.DoubleAbsoluteTolerance;
	/// <summary>Default relative tolerance for double-precision comparisons.</summary>
	public const double RelTol = FloatingPointComparer.DoubleRelativeTolerance;

	/// <summary>Tests equality using the shared absolute and relative double-precision tolerances.</summary>
	/// <param name="a">First value to compare.</param>
	/// <param name="b">Second value to compare.</param>
	[Pure]
	public static bool Approximately(double a, double b) 
		=> FloatingPointComparer.NearlyEquals(a, b);
}
