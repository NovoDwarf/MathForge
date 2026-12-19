using System.Numerics;
using MathForge.Numerics.Constants;

namespace MathForge.Signals.Oscillators;

public sealed record PulseOscillatorOptions<T> : OscillatorOptions<T> where T : IFloatingPointIeee754<T>
{
	public T DutyCycle { get; init; } = Fractions<T>.Half;
}