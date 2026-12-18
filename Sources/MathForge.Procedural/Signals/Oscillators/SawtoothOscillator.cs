using System.Numerics;
using MathForge.Numerics.Constants;

namespace MathForge.Signals.Oscillators;

[UsedImplicitly]
public sealed class SawtoothOscillator<T> : Oscillator<T> where T : IFloatingPointIeee754<T>
{
	private static readonly T Half = Fractions<T>.Half;
	
	public SawtoothOscillator(OscillatorOptions<T>? options = null) : base(options) { }

	protected override T Evaluate(T phase)
	{
		var cycle = phase / T.Tau;

		return (T.One + T.One) * (cycle - T.Floor(cycle + Half));
	}
}