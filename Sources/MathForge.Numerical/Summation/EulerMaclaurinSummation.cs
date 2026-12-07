using System.Numerics;
using MathForge.Numerics.Constants;

namespace MathForge.Numerical.Summation;

public static class EulerMaclaurinSummation
{
	public static T Calculate<T>(T lower, T upper, Func<T, T> function, Func<T, T, T> integral, Func<T, int, T> derivative, int correctionTerms = 6)
		where T : IFloatingPointIeee754<T>
	{
		ArgumentNullException.ThrowIfNull(function);
		ArgumentNullException.ThrowIfNull(integral);
		ArgumentNullException.ThrowIfNull(derivative);

		if (!T.IsFinite(lower) || !T.IsFinite(upper) || lower > upper)
		{
			throw new ArgumentOutOfRangeException(nameof(lower));
		}

		var coefficients = EulerMaclaurinCoefficients.Values;

		if (correctionTerms < 0 || correctionTerms > coefficients.Length)
			throw new ArgumentOutOfRangeException(nameof(correctionTerms));

		if (lower == upper)
			return function(lower);

		var two = Numbers<T>.Two;

		var result = integral(lower, upper) + (function(lower) + function(upper)) / two;
		var previousMagnitude = T.PositiveInfinity;

		for (var i = 0; i < correctionTerms; i++)
		{
			var order = 2 * i + 1;
			var coefficient = T.CreateChecked(coefficients[i]);

			var correction = coefficient * (derivative(upper, order) - derivative(lower, order));
			var magnitude = T.Abs(correction);

			if (magnitude > previousMagnitude)
				break;

			var next = result + correction;

			if (next == result)
				break;

			result = next;
			previousMagnitude = magnitude;
		}

		return result;
	}
}