using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Numerical.Interpolation;
using MathForge.Numerical.Interpolation.Easing;
using MathForge.Numerical.Interpolation.Linear;

namespace MathForge.Noises.Gradient.Perlin;

public sealed partial class PerlinNoise<T> where T : IFloatingPointIeee754<T>
{
	public T Sample(T x)
	{
		var y = T.Zero;
		var z = T.Zero;
		var w = T.Zero;

		ApplyInput(ref x, ref y, ref z, ref w);

		var ix = GetCell(ref x);

		var u = Smootherstep.Calculate(x);

		var a = _permutation.Hash(ix);
		var b = _permutation.Hash(ix + 1);

		var value = LinearInterpolation.Interpolate(u, Grad(a, x), Grad(b, x - T.One));

		return ApplyOutput(value, T.CreateChecked(0.5f));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static T Grad(int hash, T x)
	{
		return (hash & 1) == 0 ? x : -x;
	}
}