using System.Numerics;
using MathForge.Noises.Abstractions.Options;

namespace MathForge.Noises.Spectral;

public sealed record BrownNoiseOptions<T> : SeedNoiseOptions<T>
	where T : IFloatingPointIeee754<T>
{
	public int Octaves { get; init; } = 8;
}