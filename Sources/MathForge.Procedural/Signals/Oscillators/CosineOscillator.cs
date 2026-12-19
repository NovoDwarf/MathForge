using System.Numerics;

namespace MathForge.Signals.Oscillators;

[UsedImplicitly]
public sealed class CosineOscillator<T> : Oscillator<T> where T : IFloatingPointIeee754<T>
{
	public CosineOscillator(OscillatorOptions<T>? options = null) : base(options) { }

	protected override T Evaluate(T phase) 
		=> T.Cos(phase);
}