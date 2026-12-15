namespace MathForge.Numerical.Series.Summation;

internal static class EulerMaclaurinCoefficients
{
	// B(2k) / (2k)!
	public static ReadOnlySpan<double> Values =>
	[
		1.0 / 12.0,
		-1.0 / 720.0,
		1.0 / 30240.0,
		-1.0 / 1209600.0,
		1.0 / 47900160.0,
		-691.0 / 1307674368000.0,
		1.0 / 74724249600.0,
		-3617.0 / 10670622842880000.0
	];
}