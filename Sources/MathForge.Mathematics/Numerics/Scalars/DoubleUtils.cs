using MathForge.Numerics.Comparers;

namespace MathForge.Numerics.Scalars;

public static class DoubleUtils
{
	public const double AbsTol = FloatingPointComparer.DoubleAbsoluteTolerance;
	public const double RelTol = FloatingPointComparer.DoubleRelativeTolerance;

	[Pure]
	public static bool Approximately(double a, double b) 
		=> FloatingPointComparer.NearlyEquals(a, b);
}
