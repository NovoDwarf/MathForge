using System.Numerics;
using System.Runtime.CompilerServices;

namespace MathForge.Numerical.Interpolation.Linear;

[UsedImplicitly]
public static class LinearInterpolation
{
	[Pure]
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static T Interpolate<T>(T a, T b, T t) where T : IFloatingPoint<T>
		=> a + (b - a) * t;
	
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float Interpolate(float a, float b, float t)
		=> a + (b - a) * t;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static double Interpolate(double a, double b, double t)
		=> a + (b - a) * t;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static decimal Interpolate(decimal a, decimal b, decimal t)
		=> a + (b - a) * t;
}