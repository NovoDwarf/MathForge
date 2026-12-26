using System.Numerics;

namespace MathForge.Signals.Oscillators;

/// <summary>Produces a periodic cosine waveform.</summary>
/// <typeparam name="T">Numeric representation of sampling coordinates and values.</typeparam>
[UsedImplicitly]
public sealed class CosineOscillator<T> : Oscillator<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Initializes the waveform with the supplied signal settings or their defaults.</summary>
	public CosineOscillator(OscillatorOptions<T>? options = null) : base(options) { }

	/// <summary>Evaluates the unscaled waveform at the supplied phase.</summary>
	protected override T Evaluate(T phase) 
		=> T.Cos(phase);
}