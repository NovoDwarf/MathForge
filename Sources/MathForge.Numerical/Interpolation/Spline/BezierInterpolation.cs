using MathForge.LinearAlgebra.Vectors;

namespace MathForge.Numerical.Interpolation.Spline;

/// <summary>Evaluates a Bezier curve from its control points.</summary>
public static class BezierInterpolation
{
	/// <summary>Evaluates a Bezier curve from its control points.</summary>
	[Pure]
	public static Float2 Interpolate(Float2 p0, Float2 p1, Float2 p2, float t)
	{
		var a = Float2.Lerp(p0, p1, t);
		var b = Float2.Lerp(p1, p2, t);

		return Float2.Lerp(a, b, t);
	}
}