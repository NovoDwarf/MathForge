using MathForge.LinearAlgebra.Vectors;

namespace MathForge.Numerical.Interpolation.Linear;

[UsedImplicitly]
public static class BilinearInterpolation
{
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