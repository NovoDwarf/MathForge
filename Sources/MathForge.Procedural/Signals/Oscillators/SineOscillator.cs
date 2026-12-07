using System.Numerics;

namespace MathForge.Signals.Oscillators;

public sealed class SineOscillator<T> : Oscillator<T> where T : IFloatingPointIeee754<T>
{
	public SineOscillator(OscillatorOptions<T>? options = null) : base(options) { }

	protected override T Evaluate(T phase)
	{
		return T.Sin(phase);
	}
}