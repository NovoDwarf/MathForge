using MathForge.Numerical.SpecialFunctions.Gamma.Internals;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerical.SpecialFunctions.Zeta.Internals;

internal static class RiemannZetaReflection
{
	private const double Ln2 = 0.693147180559945309417232121458;
	private const double LnPi = 1.144729885849400174143427351353;
	private const double LnTwoPi = 1.837877066409345483560659472811;

	[Pure]
	public static double Calculate(double s)
	{
		MathGuard.ThrowIfIsNaN(s);
		MathGuard.ThrowIfPositive(s);

		if (double.IsNegativeInfinity(s))
			return double.NaN;

		if (NumericUtils.AreEqual(s, 0.0))
			return -0.5;

		if (NumericUtils.AreEqual(s % 2.0, 0.0))
			return 0.0;

		var sin = double.SinPi(s * 0.5);
		var reflected = 1.0 - s;
		
		if (NumericUtils.AreEqual(reflected, 1.0))
			return -0.5;

		var zeta = RiemannZetaEulerMaclaurin.Calculate(reflected);
		var logMagnitude = s * LnTwoPi - LnPi + Math.Log(Math.Abs(sin)) + LogGamma(reflected) + Math.Log(zeta);

		return Math.CopySign(Math.Exp(logMagnitude), sin);
	}

	private static double LogGamma(double x)
	{
		return GammaLanczos.Calculate(x);
	}
}