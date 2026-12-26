using System.Numerics;
using MathForge.Numerical.Interpolation.Easing;
using MathForge.Numerical.Interpolation.Linear;

namespace MathForge.Noise.Value;

/// <summary>Interpolates scalar lattice values across neighboring cells.</summary>
/// <typeparam name="T">Numeric representation of sampling coordinates and values.</typeparam>
public sealed partial class ValueNoise<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Evaluates the noise field at the supplied 1D coordinates.</summary>
	public T Sample(T x)
	{
		var ix = GetCell(ref x, _options.Offset.X);

		var u = Smootherstep.Calculate(x);

		var a = Hash(_seed, ix);
		var b = Hash(_seed, unchecked(ix + 1));

		var value = LinearInterpolation.Interpolate(Value(a), Value(b), u);

		return Output(value);
	}
}