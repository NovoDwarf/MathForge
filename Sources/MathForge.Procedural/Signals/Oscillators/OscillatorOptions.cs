using System.Numerics;

namespace MathForge.Signals.Oscillators;

/// <summary>Configures oscillator.</summary>
/// <typeparam name="T">Numeric representation of sampling coordinates and values.</typeparam>
public record OscillatorOptions<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Gets the number of cycles per unit of time.</summary>
	public T Frequency { get; init; } = T.One;

	/// <summary>Gets the multiplier applied to the signal magnitude.</summary>
	public T Amplitude { get; init; } = T.One;

	/// <summary>Gets the initial waveform phase.</summary>
	public T Phase { get; init; } = T.Zero;

	/// <summary>Gets the constant added to the scaled waveform.</summary>
	public T Offset { get; init; } = T.Zero;
}