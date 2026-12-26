using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Constants;

namespace MathForge.Signals.Oscillators;

[UsedImplicitly]
public sealed class SquareOscillator<T> : Oscillator<T> where T : IFloatingPointIeee754<T>
{
	private static readonly T Half = Fractions<T>.Half;
	
	public SquareOscillator(OscillatorOptions<T>? options = null) : base(options) { }

	protected override T Evaluate(T phase)
	{
		var cycle = phase / T.Tau;
		var fraction = cycle - T.Floor(cycle);

		return NumericUtils.LessThan(fraction, Half) ? T.One : -T.One;
	}
}