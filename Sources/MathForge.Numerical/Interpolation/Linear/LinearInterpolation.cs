using System.Numerics;
using System.Runtime.CompilerServices;

namespace MathForge.Numerical.Interpolation.Linear;

/// <summary>Blends endpoint values in proportion to the interpolation parameter.</summary>
public static class LinearInterpolation
{
	/// <summary>Blends endpoint values in proportion to the interpolation parameter.</summary>
	/// <typeparam name="T">Numeric representation used for the calculation.</typeparam>
	/// <param name="a">Starting value at zero.</param>
	/// <param name="b">Ending value at one.</param>
	/// <param name="t">Fraction along the interval. Values outside [0, 1] extrapolate.</param>
	/// <returns>The value of <c>a + (b - a) * t</c>.</returns>
	[Pure]
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static T Interpolate<T>(T a, T b, T t) where T : IFloatingPoint<T>
		=> a + (b - a) * t;
	
	/// <summary>Blends endpoint values in proportion to the interpolation parameter.</summary>
	/// <param name="a">Starting value at zero.</param>
	/// <param name="b">Ending value at one.</param>
	/// <param name="t">Fraction along the interval. Values outside [0, 1] extrapolate.</param>
	/// <returns>The value of <c>a + (b - a) * t</c>.</returns>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float Interpolate(float a, float b, float t)
		=> a + (b - a) * t;

	/// <summary>Blends endpoint values in proportion to the interpolation parameter.</summary>
	/// <param name="a">Starting value at zero.</param>
	/// <param name="b">Ending value at one.</param>
	/// <param name="t">Fraction along the interval. Values outside [0, 1] extrapolate.</param>
	/// <returns>The value of <c>a + (b - a) * t</c>.</returns>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static double Interpolate(double a, double b, double t)
		=> a + (b - a) * t;

	/// <summary>Blends endpoint values in proportion to the interpolation parameter.</summary>
	/// <param name="a">Starting value at zero.</param>
	/// <param name="b">Ending value at one.</param>
	/// <param name="t">Fraction along the interval. Values outside [0, 1] extrapolate.</param>
	/// <returns>The value of <c>a + (b - a) * t</c>.</returns>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static decimal Interpolate(decimal a, decimal b, decimal t)
		=> a + (b - a) * t;
}