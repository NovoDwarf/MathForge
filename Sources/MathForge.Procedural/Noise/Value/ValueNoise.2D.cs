using System.Numerics;
using MathForge.Numerical.Interpolation.Easing;
using MathForge.Numerical.Interpolation.Linear;

namespace MathForge.Noise.Value;

public sealed partial class ValueNoise<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Evaluates the noise field at the supplied 2D coordinates.</summary>
	public T Sample(T x, T y)
	{
		var ix = GetCell(ref x, _options.Offset.X);
		var iy = GetCell(ref y, _options.Offset.Y);

		var u = Smootherstep.Calculate(x);
		var v = Smootherstep.Calculate(y);

		var a = Hash(_seed, ix);
		var b = Hash(_seed, unchecked(ix + 1));

		var iy1 = unchecked(iy + 1);

		var c00 = Value(Hash(a, iy));
		var c10 = Value(Hash(b, iy));

		var c01 = Value(Hash(a, iy1));
		var c11 = Value(Hash(b, iy1));

		var x0 = LinearInterpolation.Interpolate(c00, c10, u);
		var x1 = LinearInterpolation.Interpolate(c01, c11, u);

		var value = LinearInterpolation.Interpolate(x0, x1, v);

		return Output(value);
	}
}