using System.Numerics;
using MathForge.Intervals;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Signals.Oscillators;

/// <summary>Produces a periodic pulse waveform.</summary>
/// <typeparam name="T">Numeric representation of sampling coordinates and values.</typeparam>
[UsedImplicitly]
public sealed class PulseOscillator<T> : Oscillator<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Gets the fraction of each cycle spent at the high level.</summary>
	public T DutyCycle { get; }

	/// <summary>Initializes the waveform with the supplied signal settings or their defaults.</summary>
	public PulseOscillator(PulseOscillatorOptions<T>? options = null) : base(options)
	{
		options ??= new PulseOscillatorOptions<T>();
		
		DutyCycle = options.DutyCycle;
		
		MathGuard.ThrowIfNotFinite(DutyCycle);
		MathGuard.ThrowIfNotInRange(DutyCycle, Interval.Normalized<T>());
	}

	/// <summary>Evaluates the unscaled waveform at the supplied phase.</summary>
	protected override T Evaluate(T phase)
	{
		var cycle = phase / T.Tau;
		var fraction = cycle - T.Floor(cycle);

		return NumericUtils.LessThan(fraction, DutyCycle) ? T.One : -T.One;
	}
}