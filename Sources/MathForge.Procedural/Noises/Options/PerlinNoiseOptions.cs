using System.ComponentModel.DataAnnotations;
using System.Numerics;

namespace MathForge.Noises.Options;

public sealed record PerlinNoiseOptions<T> : SeedNoiseOptions<T> where T : IFloatingPointIeee754<T>
{
	[Range(16, 4096)]
	public int Size { get; init; } = 256;
}