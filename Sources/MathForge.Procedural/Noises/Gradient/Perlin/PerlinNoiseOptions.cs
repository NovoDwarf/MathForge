using System.ComponentModel.DataAnnotations;
using System.Numerics;
using MathForge.Noises.Abstractions.Options;

namespace MathForge.Noises.Gradient.Options;

public sealed record PerlinNoiseOptions<T> : SeedNoiseOptions<T> where T : IFloatingPointIeee754<T>
{
	[Range(16, 4096)]
	public int Size { get; init; } = 256;
}