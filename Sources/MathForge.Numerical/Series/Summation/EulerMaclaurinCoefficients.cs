using System.Numerics;

namespace MathForge.Numerical.Series.Summation;

internal static class EulerMaclaurinCoefficients<T> where T : IFloatingPointIeee754<T>
{
	// B(2k) / (2k)!
	public static ReadOnlySpan<T> Values => Coefficients;

	private static readonly T[] Coefficients =
	[
		T.CreateChecked(1.0 / 12.0),
		T.CreateChecked(-1.0 / 720.0),
		T.CreateChecked(1.0 / 30240.0),
		T.CreateChecked(-1.0 / 1209600.0),
		T.CreateChecked(1.0 / 47900160.0),
		T.CreateChecked(-691.0 / 1307674368000.0),
		T.CreateChecked(1.0 / 74724249600.0),
		T.CreateChecked(-3617.0 / 10670622842880000.0)
	];
}