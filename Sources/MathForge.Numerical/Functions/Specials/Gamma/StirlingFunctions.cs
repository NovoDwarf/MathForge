using System.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerical.Functions.Specials.Gamma;

public static class StirlingFunctions
{
	private const double AsymptoticThreshold = 16.0;

	public static T Error<T>(T x) where T : IFloatingPointIeee754<T>
	{
		return T.CreateSaturating(Error(double.CreateChecked(x)));
	}

	public static double Error(double x)
	{
		MathArgumentException.ThrowIfNotFinite(x);
		MathArgumentException.ThrowIfNegativeOrZero(x);

		if (x < AsymptoticThreshold)
			return LogGammaFunction.Calculate(x + 1.0) - (x + 0.5) * Math.Log(x) + x - MathC.LogSqrtTwoPi;

		return AsymptoticError(x);
	}

	private static double AsymptoticError(double x)
	{
		var inverse = 1.0 / x;
		var squared = inverse * inverse;

		return inverse * (
			1.0 / 12.0
			+ squared * (
				-1.0 / 360.0
				+ squared * (
					1.0 / 1260.0
					+ squared * (
						-1.0 / 1680.0
						+ squared / 1188.0))));
	}
}