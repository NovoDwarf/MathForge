using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Numerical.Interpolation.Easing;
using MathForge.Numerical.Interpolation.Linear;

namespace MathForge.Noise.Gradient.Perlin;

public sealed partial class PerlinNoise<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Evaluates the noise field at the supplied 2D coordinates.</summary>
	public T Sample(T x, T y)
	{
		var z = T.Zero;
		var w = T.Zero;
		
		ApplyInput(ref x, ref y, ref z, ref w);

		var ix = GetCell(ref x);
		var iy = GetCell(ref y);

		var u = Smootherstep.Calculate(x);
		var v = Smootherstep.Calculate(y);

		var a = _permutation.Hash(ix);
		var b = _permutation.Hash(ix + 1);

		var aa = _permutation[a + iy];
		var ab = _permutation[a + iy + 1];

		var ba = _permutation[b + iy];
		var bb = _permutation[b + iy + 1];

		var lower = LinearInterpolation.Interpolate(Grad(aa, x, y), Grad(ba, x - T.One, y), u);
		var upper = LinearInterpolation.Interpolate(Grad(ab, x, y - T.One), Grad(bb, x - T.One, y - T.One), u);

		return ApplyOutput(LinearInterpolation.Interpolate(lower, upper, v), T.CreateChecked(2f));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static T Grad(int hash, T x, T y)
	{
		var u = (hash & 1) == 0 ? x : -x;
		var v = (hash & 2) == 0 ? y : -y;

		return u + v;
	}
}