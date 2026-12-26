using System.Numerics;
using MathForge.Numerics.Constants;

namespace MathForge.Signals.Oscillators;

/// <summary>Configures pulse oscillator.</summary>
/// <typeparam name="T">Numeric representation of sampling coordinates and values.</typeparam>
public sealed record PulseOscillatorOptions<T> : OscillatorOptions<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Gets the fraction of each cycle spent at the high level.</summary>
	public T DutyCycle { get; init; } = Fractions<T>.Half;
}