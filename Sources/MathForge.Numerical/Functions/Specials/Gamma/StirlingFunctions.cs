using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerical.Functions.Specials.Gamma;

public static class StirlingFunctions
{

	public static double Error(double x)
	{
		MathArgumentException.ThrowIfNotFinite(x);
		MathArgumentException.ThrowIfNegativeOrZero(x);

		if (x < 16.0)
			return LogGammaFunction.Calculate(x + 1.0) - (x + 0.5) * Math.Log(x) + x - MathC.LogSqrtTwoPi;

		var inverse = 1.0 / x;
		var inverseSquared = inverse * inverse;

		return inverse *
		       (
			       1.0 / 12.0 - inverseSquared *
			       (
				       1.0 / 360.0 - inverseSquared *
				       (
					       1.0 / 1260.0 - inverseSquared *
					       (
						       1.0 / 1680.0 - inverseSquared / 1188.0
					       )
				       )
			       )
		       );
	}
}