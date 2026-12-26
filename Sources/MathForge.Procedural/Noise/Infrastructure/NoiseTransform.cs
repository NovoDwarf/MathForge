using System.Numerics;
using MathForge.Noise.Abstractions.Options;
using MathForge.Numerics;
using MathForge.Numerics.Constants;

namespace MathForge.Noise.Infrastructure;

public static class NoiseTransform<T> where T : IFloatingPointIeee754<T>
{
	public static T Coordinate(T value, T scale, T offset) 
		=> value * scale + offset;

	public static T Normalize(T value) 
		=> (value + T.One) * Fractions<T>.Half;

	public static T Denormalize(T value) 
		=> value * Numbers<T>.Two - T.One;

	public static T Output(T value, ScalarNoiseOptions<T> options) 
		=> Output(value, T.One, options);

	public static T Output(T value, T magnitude, ScalarNoiseOptions<T> options)
	{
		if (options.Normalize01)
			value = Normalize(value / magnitude);

		if (options.Invert)
			value = options.Normalize01 ? T.One - value : -value;

		if (!NumericUtils.AreEqual(options.Power, T.One))
			value = T.CopySign(T.Pow(T.Abs(value), options.Power), value);

		value = value * options.Amplitude + options.Bias;

		return options.Clamp01
			? T.Clamp(value, T.Zero, T.One)
			: value;
	}
}