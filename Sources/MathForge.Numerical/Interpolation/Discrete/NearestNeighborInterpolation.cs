using MathForge.LinearAlgebra.Vectors;
using Float3 = MathForge.LinearAlgebra.Vectors.Float3;

namespace MathForge.Numerical.Interpolation.Discrete;

[UsedImplicitly]
public static class NearestNeighborInterpolation
{
	[Pure]
	public static T Interpolate<T>(
		T topLeft, T topRight,
		T bottomLeft, T bottomRight,
		Float2 position)
	{
		var right = position.X >= 0.5f;
		var bottom = position.Y >= 0.5f;

		return (right, bottom) switch
		{
			(false, false) => topLeft,
			(true, false)  => topRight,
			(false, true)  => bottomLeft,
			(true, true)   => bottomRight
		};
	}

	[Pure]
	public static T Interpolate<T>(
		T frontTopLeft, T frontTopRight,
		T frontBottomLeft, T frontBottomRight,
		T backTopLeft, T backTopRight,
		T backBottomLeft, T backBottomRight,
		Float3 position)
	{
		var right = position.X >= 0.5f;
		var bottom = position.Y >= 0.5f;
		var back = position.Z >= 0.5f;

		return (right, bottom, back) switch
		{
			(false, false, false) => frontTopLeft,
			(true,  false, false) => frontTopRight,
			(false, true,  false) => frontBottomLeft,
			(true,  true,  false) => frontBottomRight,

			(false, false, true)  => backTopLeft,
			(true,  false, true)  => backTopRight,
			(false, true,  true)  => backBottomLeft,
			(true,  true,  true)  => backBottomRight
		};
	}
}