using JetBrains.Annotations;
using MathForge.Numerical.Functions.Specials.Gamma.Internals;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerical.Functions.Specials.Zeta.Internals;

internal static class RiemannZetaReflection
{
	private const double Ln2 = 0.693147180559945309417232121458;
	private const double LnPi = 1.144729885849400174143427351353;
	private const double LnTwoPi = 1.837877066409345483560659472811;

	[Pure]
	public static double Calculate(double s)
	{
		MathArgumentException.ThrowIfIsNaN(s);
		MathArgumentException.ThrowIfPositive(s);

		if (double.IsNegativeInfinity(s))
			return double.NaN;

		if (s == 0.0)
			return -0.5;

		if (s % 2.0 == 0.0)
			return 0.0;

		var sin = double.SinPi(s * 0.5);
		var reflected = 1.0 - s;
		
		if (reflected == 1.0)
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