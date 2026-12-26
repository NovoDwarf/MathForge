using System.Numerics;

namespace MathForge.Noise.Abstractions.Options;

/// <summary>Controls input scaling and offsets and shapes the scalar output of a noise source.</summary>
/// <typeparam name="T">Numeric representation of sampling coordinates and values.</typeparam>
public abstract record ScalarNoiseOptions<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Gets the multiplier applied to input coordinates.</summary>
	public T Scale { get; init; } = T.One;

	/// <summary>Gets the coordinate translation applied before sampling.</summary>
	public (T X, T Y, T Z, T W) Offset { get; init; } = (T.Zero, T.Zero, T.Zero, T.Zero);

	/// <summary>Gets the multiplier applied to the signal magnitude.</summary>
	public T Amplitude { get; init; } = T.One;

	/// <summary>Gets the additive output adjustment.</summary>
	public T Bias { get; init; } = T.Zero;

	/// <summary>Gets the exponent used to shape the noise amplitude.</summary>
	public T Power { get; init; } = T.One;

	/// <summary>Maps the nominal signed noise range to the unit interval.</summary>
	public bool Normalize01 { get; init; }

	/// <summary>Limits the output to the closed unit interval.</summary>
	public bool Clamp01 { get; init; }

	/// <summary>Reverses the output polarity.</summary>
	public bool Invert { get; init; }
}