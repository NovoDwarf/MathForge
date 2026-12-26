using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Numerical.Interpolation.Easing;
using MathForge.Numerical.Interpolation.Linear;

namespace MathForge.Noise.Gradient.Perlin;

public sealed partial class PerlinNoise<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Evaluates the noise field at the supplied 3D coordinates.</summary>
	public T Sample(T x, T y, T z)
	{
		var w = T.Zero;
		
		ApplyInput(ref x, ref y, ref z, ref w);

		var ix = GetCell(ref x);
		var iy = GetCell(ref y);
		var iz = GetCell(ref z);

		var u = Smootherstep.Calculate(x);
		var v = Smootherstep.Calculate(y);
		var uv = Smootherstep.Calculate(z);

		var a = _permutation[ix] + iy;
		var b = _permutation[ix + 1] + iy;

		var aa = _permutation[a] + iz;
		var ab = _permutation[a + 1] + iz;

		var ba = _permutation[b] + iz;
		var bb = _permutation[b + 1] + iz;
		
		var x1 = x - T.One;
		var y1 = y - T.One;
		var z1 = z - T.One;

		var c000 = Grad(_permutation[aa], x, y, z);
		var c100 = Grad(_permutation[ba], x1, y, z);

		var c010 = Grad(_permutation[ab], x, y1, z);
		var c110 = Grad(_permutation[bb], x1, y1, z);

		var c001 = Grad(_permutation[aa + 1], x, y, z1);
		var c101 = Grad(_permutation[ba + 1], x1, y, z1);

		var c011 = Grad(_permutation[ab + 1], x, y1, z1);
		var c111 = Grad(_permutation[bb + 1], x1, y1, z1);

		var x00 = LinearInterpolation.Interpolate(c000, c100, u);
		var x10 = LinearInterpolation.Interpolate(c010, c110, u);
		var x01 = LinearInterpolation.Interpolate(c001, c101, u);
		var x11 = LinearInterpolation.Interpolate(c011, c111, u);

		var y0 = LinearInterpolation.Interpolate(x00, x10, v);
		var y2 = LinearInterpolation.Interpolate(x01, x11, v);

		var value = LinearInterpolation.Interpolate(y0, y2, uv);

		return ApplyOutput(value, T.CreateChecked(2f));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static T Grad(int hash, T x, T y, T z)
	{
		var h = hash & 15;
		var u = h < 8 ? x : y;
		var v = h < 4 
			? y
			: h is 12 or 14
				? x
				: z;

		return ((h & 1) == 0 ? u : -u) + ((h & 2) == 0 ? v : -v);
	}
}