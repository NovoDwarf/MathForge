using JetBrains.Annotations;
using MathForge.Utilities.Comparers;

namespace MathForge.Utilities;

public static class DoubleUtils
{
	public const double AbsTol = FloatingPointComparer.DoubleAbsoluteTolerance;
	public const double RelTol = FloatingPointComparer.DoubleRelativeTolerance;

	[Pure]
	public static bool Approximately(double a, double b)
	{
		return FloatingPointComparer.NearlyEquals(a, b);
	}
}
