using System.Numerics;
using MathForge.Geometry.Primitives;
using MathForge.Numerics.Exceptions;

namespace MathForge.Numerical.Interpolation.Polynomial;

/// <summary>Evaluates an interpolating polynomial using divided differences.</summary>
public static class NewtonInterpolation
{
	// TODO: recalculating coefficients every interpolation

	/// <summary>Evaluates an interpolating polynomial using divided differences.</summary>
	/// <typeparam name="T">Numeric representation used for the calculation.</typeparam>
	[Pure]
	public static T Interpolate<T>(ReadOnlySpan<Point2<T>> values, T x) where T : INumber<T>
	{
		MathGuard.ThrowIfZero(values.Length, nameof(values));
		
		var coefficients = CalculateCoefficients(values);
		var result = coefficients[^1];

		for (var i = coefficients.Length - 2; i >= 0; i--)
			result = coefficients[i] + (x - values[i].X) * result;

		return result;
	}

	private static T[] CalculateCoefficients<T>(ReadOnlySpan<Point2<T>> values) where T : INumber<T>
	{
		var count = values.Length;
		var coefficients = new T[count];

		for (var i = 0; i < count; i++)
			coefficients[i] = values[i].Y;

		for (var j = 1; j < count; j++)
		for (var i = count - 1; i >= j; i--)
			coefficients[i] = (coefficients[i] - coefficients[i - 1]) / (values[i].X - values[i - j].X);

		return coefficients;
	}
}