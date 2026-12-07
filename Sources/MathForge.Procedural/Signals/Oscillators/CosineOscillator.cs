using System.Numerics;

namespace MathForge.Signals.Oscillators;

public sealed class CosineOscillator<T> : Oscillator<T> where T : IFloatingPointIeee754<T>
{
	public CosineOscillator(OscillatorOptions<T>? options = null) : base(options) { }

	protected override T Evaluate(T phase)
	{
		return T.Cos(phase);
	}
}