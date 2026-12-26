using MathForge.LinearAlgebra.Vectors;

namespace MathForge.Numerical.Interpolation.Linear;

/// <summary>Interpolates between four corner values along two axes.</summary>
public static class BilinearInterpolation
{
	/// <summary>Interpolates between four corner values along two axes.</summary>
	[Pure]
	public static float Interpolate(
		float topLeft, float topRight,
		float bottomLeft, float bottomRight,
		Float2 coordinate)
	{
		var top = LinearInterpolation.Interpolate(topLeft, topRight, coordinate.X);
		var bottom = LinearInterpolation.Interpolate(bottomLeft, bottomRight, coordinate.X);

		return LinearInterpolation.Interpolate(top, bottom, coordinate.Y);
	}
}