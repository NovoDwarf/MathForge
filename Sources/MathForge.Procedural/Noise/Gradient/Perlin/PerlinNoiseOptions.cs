using System.ComponentModel.DataAnnotations;
using System.Numerics;
using MathForge.Noise.Abstractions.Options;

namespace MathForge.Noise.Gradient.Perlin;

/// <summary>Controls sampling and seeding of Perlin noise.</summary>
/// <typeparam name="T">Numeric representation of sampling coordinates and values.</typeparam>
public sealed record PerlinNoiseOptions<T> : SeedNoiseOptions<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Gets the size of the gradient permutation table.</summary>
	[Range(16, 4096)]
	public int Size { get; init; } = 256;
}