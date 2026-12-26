using System.Numerics;
using MathForge.Numerics;
using MathForge.Numerics.Constants;

namespace MathForge.Signals.Oscillators;

/// <summary>Produces a periodic square waveform.</summary>
/// <typeparam name="T">Numeric representation of sampling coordinates and values.</typeparam>
[UsedImplicitly]
public sealed class SquareOscillator<T> : Oscillator<T> where T : IFloatingPointIeee754<T>
{
	private static readonly T Half = Fractions<T>.Half;
	
	/// <summary>Initializes the waveform with the supplied signal settings or their defaults.</summary>
	public SquareOscillator(OscillatorOptions<T>? options = null) : base(options) { }

	/// <summary>Evaluates the unscaled waveform at the supplied phase.</summary>
	protected override T Evaluate(T phase)
	{
		var cycle = phase / T.Tau;
		var fraction = cycle - T.Floor(cycle);

		return NumericUtils.LessThan(fraction, Half) ? T.One : -T.One;
	}
}