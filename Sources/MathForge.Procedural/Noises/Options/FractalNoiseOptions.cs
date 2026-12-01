using System.Numerics;

namespace MathForge.Noises.Options;

public record FractalNoiseOptions<T> : BaseNoiseOptions<T> where T : IFloatingPointIeee754<T>
{
	public int Octaves { get; init; } = 6;
	public float Persistence { get; init; } = 0.5f;
	public float Lacunarity { get; init; } = 2.0f;
	public FractalType Type { get; init; } = FractalType.FBM;
}