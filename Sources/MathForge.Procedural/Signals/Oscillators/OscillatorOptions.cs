using System.Numerics;

namespace MathForge.Signals.Oscillators;

public record OscillatorOptions<T> where T : IFloatingPointIeee754<T>
{
	public T Frequency { get; init; } = T.One;

	public T Amplitude { get; init; } = T.One;

	public T Phase { get; init; } = T.Zero;

	public T Offset { get; init; } = T.Zero;
}