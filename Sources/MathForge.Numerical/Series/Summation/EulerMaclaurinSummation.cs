using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerical.Series.Summation;

public static class EulerMaclaurinSummation
{
	public static T Calculate<T>(T lower, T upper, Func<T, T> function, Func<T, T, T> integral, Func<T, int, T> derivative, int correctionTerms = 6) where T : IFloatingPointIeee754<T>
	{
		MathGuard.ThrowIfNull(function);
		MathGuard.ThrowIfNull(integral);
		MathGuard.ThrowIfNull(derivative);

		MathGuard.ThrowIfNotFinite(lower, MathGuardExceptionKind.OutOfRangeDefault, nameof(lower), null);
		MathGuard.ThrowIfNotFinite(upper, MathGuardExceptionKind.OutOfRangeDefault, nameof(lower), null);
		MathGuard.ThrowIfGreaterThan(lower, upper, MathGuardExceptionKind.OutOfRangeDefault, nameof(lower), null);

		var coefficients = EulerMaclaurinCoefficients<T>.Values;

		MathGuard.ThrowIfNotInRange(correctionTerms, 0, coefficients.Length, MathGuardExceptionKind.OutOfRangeDefault, nameof(correctionTerms), null);

		if (NumericUtils.Approximately(lower, upper, T.Zero))
			return function(lower);

		var two = Numbers<T>.Two;

		var result = integral(lower, upper) + (function(lower) + function(upper)) / two;
		var previousMagnitude = T.PositiveInfinity;

		for (var i = 0; i < correctionTerms; i++)
		{
			var order = 2 * i + 1;
			var coefficient = coefficients[i];

			var correction = coefficient * (derivative(upper, order) - derivative(lower, order));
			var magnitude = T.Abs(correction);

			if (NumericUtils.GreaterThan(magnitude, previousMagnitude, T.Zero))
				break;

			var next = result + correction;

			if (NumericUtils.Approximately(next, result, T.Zero))
				break;

			result = next;
			previousMagnitude = magnitude;
		}

		return result;
	}
}