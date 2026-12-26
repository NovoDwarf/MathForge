using System.Numerics;
using MathForge.Hashing.Abstractions;
using MathForge.Hashing.Functions;

namespace MathForge.Noise.Abstractions.Options;

/// <summary>Selects the hash function and seed used to generate noise.</summary>
/// <typeparam name="T">Numeric representation of sampling coordinates and values.</typeparam>
public record HashNoiseOptions<T> : SeedNoiseOptions<T> 
	where T : IFloatingPointIeee754<T>
{
	/// <summary>Gets the hash implementation used to mix lattice coordinates.</summary>
	public IHash64 Hash { get; init; } = SplitMix64Hash.Instance;
}