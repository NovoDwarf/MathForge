using System.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Signals.Oscillators;

public abstract class Oscillator<T> : IOscillator<T>
	where T : IFloatingPointIeee754<T>
{
	public T Frequency { get; }

	public T Amplitude { get; }

	public T Phase { get; }

	public T Offset { get; }

	public T Period => T.One / Frequency;

	public T AngularFrequency { get; }

	protected Oscillator(OscillatorOptions<T>? options = null)
	{
		options ??= new OscillatorOptions<T>();

		MathArgumentException.ThrowIfNotFinite(options.Frequency);
		MathArgumentException.ThrowIfLessThan(options.Amplitude, T.Zero);
		
		Frequency = options.Frequency;
		Amplitude = options.Amplitude;
		Phase = options.Phase;
		Offset = options.Offset;

		AngularFrequency = T.Tau * Frequency;
	}

	public T Sample(T time)
	{
		var phase = AngularFrequency * time + Phase;

		return Amplitude * Evaluate(phase) + Offset;
	}

	protected abstract T Evaluate(T phase);
}