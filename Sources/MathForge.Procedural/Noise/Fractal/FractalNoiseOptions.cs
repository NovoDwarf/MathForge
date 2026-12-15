using System.Numerics;
using MathForge.Noises.Abstractions.Options;
using MathForge.Numerics.Constants;

namespace MathForge.Noises.Fractal;

public record FractalNoiseOptions<T> : ScalarNoiseOptions<T> where T : IFloatingPointIeee754<T>
{
	public int Octaves { get; init; } = 6;

	public T Persistence { get; init; } = Fractions<T>.Half;

	public T Lacunarity { get; init; } = Numbers<T>.Two;

	public FractalType Type { get; init; } = FractalType.FBM;

	public bool NormalizeAmplitude { get; init; } = true;
}