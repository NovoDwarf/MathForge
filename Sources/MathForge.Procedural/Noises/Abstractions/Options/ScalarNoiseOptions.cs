using System.Numerics;

namespace MathForge.Noises.Abstractions.Options;

public abstract record ScalarNoiseOptions<T> where T : IFloatingPointIeee754<T>
{
	public T Scale { get; init; } = T.One;

	public (T X, T Y, T Z, T W) Offset { get; init; } = (T.Zero, T.Zero, T.Zero, T.Zero);

	public T Amplitude { get; init; } = T.One;

	public T Bias { get; init; } = T.Zero;

	public T Power { get; init; } = T.One;

	public bool Normalize01 { get; init; }

	public bool Clamp01 { get; init; }

	public bool Invert { get; init; }
}