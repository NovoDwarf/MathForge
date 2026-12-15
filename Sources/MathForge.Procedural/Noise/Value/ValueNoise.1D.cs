using System.Numerics;
using MathForge.Numerical.Interpolation;
using MathForge.Numerical.Interpolation.Easing;
using MathForge.Numerical.Interpolation.Linear;

namespace MathForge.Noises.Value;

public sealed partial class ValueNoise<T> where T : IFloatingPointIeee754<T>
{
	public T Sample(T x)
	{
		var ix = GetCell(ref x, _options.Offset.X);

		var u = Smootherstep.Calculate(x);

		var a = Hash(_seed, ix);
		var b = Hash(_seed, unchecked(ix + 1));

		var value = LinearInterpolation.Interpolate(u, Value(a), Value(b));

		return Output(value);
	}
}