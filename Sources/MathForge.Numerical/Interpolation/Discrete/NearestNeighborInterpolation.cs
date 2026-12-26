using MathForge.LinearAlgebra.Vectors;
using Float3 = MathForge.LinearAlgebra.Vectors.Float3;
using MathForge.Numerics;

namespace MathForge.Numerical.Interpolation.Discrete;

/// <summary>Selects the sample nearest to the interpolation position.</summary>
[UsedImplicitly]
public static class NearestNeighborInterpolation
{
	/// <summary>Selects the sample nearest to the interpolation position.</summary>
	/// <typeparam name="T">Numeric representation used for the calculation.</typeparam>
	[Pure]
	public static T Interpolate<T>(
		T topLeft, T topRight,
		T bottomLeft, T bottomRight,
		Float2 position)
	{
		var right = NumericUtils.GreaterThanOrEqual(position.X, 0.5f);
		var bottom = NumericUtils.GreaterThanOrEqual(position.Y, 0.5f);

		return (right, bottom) switch
		{
			(false, false) => topLeft,
			(true, false)  => topRight,
			(false, true)  => bottomLeft,
			(true, true)   => bottomRight
		};
	}

	/// <summary>Selects the sample nearest to the interpolation position.</summary>
	/// <typeparam name="T">Numeric representation used for the calculation.</typeparam>
	[Pure]
	public static T Interpolate<T>(
		T frontTopLeft, T frontTopRight,
		T frontBottomLeft, T frontBottomRight,
		T backTopLeft, T backTopRight,
		T backBottomLeft, T backBottomRight,
		Float3 position)
	{
		var right = NumericUtils.GreaterThanOrEqual(position.X, 0.5f);
		var bottom = NumericUtils.GreaterThanOrEqual(position.Y, 0.5f);
		var back = NumericUtils.GreaterThanOrEqual(position.Z, 0.5f);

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