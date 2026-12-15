using System.Numerics;
using MathForge.Noise.Abstractions.Options;

namespace MathForge.Noise.Spectral;

public sealed record BrownNoiseOptions<T> : SeedNoiseOptions<T>
	where T : IFloatingPointIeee754<T>
{
	public int Octaves { get; init; } = 8;
}