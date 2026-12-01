using System.Numerics;
using MathForge.LinearAlgebra.Vectors;
using MathForge.Random.Abstractions;
using MathForge.Random.Generators;

namespace MathForge.Noises.Options;

public abstract record BaseNoiseOptions<T> where T : IFloatingPointIeee754<T>
{
	public T Scale { get; init; } = T.One;

	public (T X, T Y, T Z, T W) Offset { get; init; } = (T.Zero, T.Zero, T.Zero, T.Zero);

	public T Amplitude { get; init; } = T.One;

	public T Bias { get; init; } = T.Zero;

	public T Power { get; init; } = T.One;

	public bool Normalize01 { get; init; }

	public bool Clamp01 { get; init; } = true;

	public bool Invert { get; init; }
}