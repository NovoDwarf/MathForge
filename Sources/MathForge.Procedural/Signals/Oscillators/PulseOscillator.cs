using System.Numerics;
using MathForge.Intervals;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;

namespace MathForge.Signals.Oscillators;

[UsedImplicitly]
public sealed class PulseOscillator<T> : Oscillator<T> where T : IFloatingPointIeee754<T>
{
	public T DutyCycle { get; }

	public PulseOscillator(PulseOscillatorOptions<T>? options = null) : base(options)
	{
		options ??= new PulseOscillatorOptions<T>();
		
		DutyCycle = options.DutyCycle;
		
		MathGuard.ThrowIfNotFinite(DutyCycle);
		MathGuard.ThrowIfNotInRange(DutyCycle, Interval.Normalized<T>());
	}

	protected override T Evaluate(T phase)
	{
		var cycle = phase / T.Tau;
		var fraction = cycle - T.Floor(cycle);

		return NumericUtils.LessThan(fraction, DutyCycle) ? T.One : -T.One;
	}
}