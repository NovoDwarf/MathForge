using System.Numerics;
using MathForge.Numerical.Interpolation;
using MathForge.Numerical.Interpolation.Easing;
using MathForge.Numerical.Interpolation.Linear;

namespace MathForge.Noises.Value;

public sealed partial class ValueNoise<T> where T : IFloatingPointIeee754<T>
{
	public T Sample(T x, T y, T z)
	{
		var ix = GetCell(ref x, _options.Offset.X);
		var iy = GetCell(ref y, _options.Offset.Y);
		var iz = GetCell(ref z, _options.Offset.Z);

		var u = Smootherstep.Calculate(x);
		var v = Smootherstep.Calculate(y);
		var w = Smootherstep.Calculate(z);

		var iy1 = unchecked(iy + 1);
		var iz1 = unchecked(iz + 1);

		var a = Hash(_seed, ix);
		var b = Hash(_seed, unchecked(ix + 1));

		var aa = Hash(a, iy);
		var ab = Hash(a, iy1);
		var ba = Hash(b, iy);
		var bb = Hash(b, iy1);

		var c000 = Value(Hash(aa, iz));
		var c100 = Value(Hash(ba, iz));

		var c010 = Value(Hash(ab, iz));
		var c110 = Value(Hash(bb, iz));

		var c001 = Value(Hash(aa, iz1));
		var c101 = Value(Hash(ba, iz1));

		var c011 = Value(Hash(ab, iz1));
		var c111 = Value(Hash(bb, iz1));

		var x00 = LinearInterpolation.Interpolate(u, c000, c100);
		var x10 = LinearInterpolation.Interpolate(u, c010, c110);
		var x01 = LinearInterpolation.Interpolate(u, c001, c101);
		var x11 = LinearInterpolation.Interpolate(u, c011, c111);

		var y0 = LinearInterpolation.Interpolate(v, x00, x10);
		var y1 = LinearInterpolation.Interpolate(v, x01, x11);

		var value = LinearInterpolation.Interpolate(w, y0, y1);

		return Output(value);
	}
}