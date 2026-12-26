using System.Numerics;
using MathForge.Noise.Abstractions.Options;
using MathForge.Numerics;
using MathForge.Numerics.Constants;

namespace MathForge.Noise.Infrastructure;

/// <summary>Applies coordinate and output transformations shared by noise sources.</summary>
/// <typeparam name="T">Numeric representation of sampling coordinates and values.</typeparam>
public static class NoiseTransform<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Multiplies the coordinate by the scale and adds the offset.</summary>
	public static T Coordinate(T value, T scale, T offset) 
		=> value * scale + offset;

	/// <summary>Maps the signed range [-1, 1] to [0, 1].</summary>
	public static T Normalize(T value) 
		=> (value + T.One) * Fractions<T>.Half;

	/// <summary>Maps the unit interval to the signed range [-1, 1].</summary>
	public static T Denormalize(T value) 
		=> value * Numbers<T>.Two - T.One;

	/// <summary>Applies the configured amplitude, shaping and range adjustments to a noise sample.</summary>
	public static T Output(T value, ScalarNoiseOptions<T> options) 
		=> Output(value, T.One, options);

	/// <summary>Applies the configured amplitude, shaping and range adjustments to a noise sample.</summary>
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