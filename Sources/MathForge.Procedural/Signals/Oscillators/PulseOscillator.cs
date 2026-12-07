using System.Numerics;
using MathForge.Intervals;
using MathForge.LinearAlgebra.Vectors;
using MathForge.Numerics.Exceptions;

namespace MathForge.Signals.Oscillators;

public sealed class PulseOscillator<T> : Oscillator<T> where T : IFloatingPointIeee754<T>
{
	public T DutyCycle { get; }

	public PulseOscillator(PulseOscillatorOptions<T>? options = null) : base(options)
	{
		options ??= new PulseOscillatorOptions<T>();
		
		DutyCycle = options.DutyCycle;
		
		MathArgumentException.ThrowIfNotFinite(DutyCycle);
		MathArgumentException.ThrowIfNotInRange(DutyCycle, Interval<T>.Normalized);
	}

	protected override T Evaluate(T phase)
	{
		var cycle = phase / T.Tau;
		var fraction = cycle - T.Floor(cycle);

		return fraction < DutyCycle ? T.One : -T.One;
	}
}