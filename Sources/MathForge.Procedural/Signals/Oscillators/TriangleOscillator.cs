using System.Numerics;
using MathForge.Numerics.Constants;

namespace MathForge.Signals.Oscillators;

/// <summary>Produces a periodic triangle waveform.</summary>
/// <typeparam name="T">Numeric representation of sampling coordinates and values.</typeparam>
[UsedImplicitly]
public sealed class TriangleOscillator<T> : Oscillator<T> where T : IFloatingPointIeee754<T>
{
	private static readonly T Four = Numbers<T>.Four;
	private static readonly T Half = Fractions<T>.Half;
	private static readonly T Quarter = Fractions<T>.Quarter;
	
	/// <summary>Initializes the waveform with the supplied signal settings or their defaults.</summary>
	public TriangleOscillator(OscillatorOptions<T>? options = null) : base(options) { }
	
	/// <summary>Evaluates the unscaled waveform at the supplied phase.</summary>
	protected override T Evaluate(T phase)
	{
		var cycle = phase / T.Tau;

		var shifted = cycle + Quarter;
		var fraction = shifted - T.Floor(shifted);

		return T.One - Four * T.Abs(fraction - Half);
	}
}