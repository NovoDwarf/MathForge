using System.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Signals.Oscillators;

/// <summary>Converts time to phase and applies amplitude and offset to the waveform.</summary>
/// <typeparam name="T">Numeric representation of sampling coordinates and values.</typeparam>
public abstract class Oscillator<T> : IOscillator<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Gets the number of cycles per unit of time.</summary>
	public T Frequency { get; }

	/// <summary>Gets the multiplier applied to the signal magnitude.</summary>
	public T Amplitude { get; }

	/// <summary>Gets the initial waveform phase.</summary>
	public T Phase { get; }

	/// <summary>Gets the constant added to the scaled waveform.</summary>
	public T Offset { get; }

	/// <summary>Gets the time required for one complete cycle.</summary>
	public T Period => T.One / Frequency;

	/// <summary>Gets the phase advance in radians per unit of time.</summary>
	public T AngularFrequency { get; }

	/// <summary>Initializes the waveform with the supplied signal settings or their defaults.</summary>
	protected Oscillator(OscillatorOptions<T>? options = null)
	{
		options ??= new OscillatorOptions<T>();

		MathGuard.ThrowIfNotFinite(options.Frequency);
		MathGuard.ThrowIfLessThan(options.Amplitude, T.Zero);
		
		Frequency = options.Frequency;
		Amplitude = options.Amplitude;
		Phase = options.Phase;
		Offset = options.Offset;

		AngularFrequency = T.Tau * Frequency;
	}

	/// <summary>Evaluates the signal at the supplied time.</summary>
	public T Sample(T time)
	{
		var phase = AngularFrequency * time + Phase;

		return Amplitude * Evaluate(phase) + Offset;
	}

	/// <summary>Evaluates the unscaled waveform at the supplied phase.</summary>
	protected abstract T Evaluate(T phase);
}