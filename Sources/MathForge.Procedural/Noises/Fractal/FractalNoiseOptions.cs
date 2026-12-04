using System.Numerics;
using MathForge.Noises.Abstractions.Options;
using MathForge.Noises.Fractal.Enums;
using MathForge.Numerics.Constants;

namespace MathForge.Noises.Fractal.Options;

public record FractalNoiseOptions<T> : ScalarNoiseOptions<T> where T : IFloatingPointIeee754<T>
{
	public int Octaves { get; init; } = 6;

	public T Persistence { get; init; } = Numbers<T>.Half;

	public T Lacunarity { get; init; } = Numbers<T>.Two;

	public FractalType Type { get; init; } = FractalType.FBM;

	public bool NormalizeAmplitude { get; init; } = true;
}