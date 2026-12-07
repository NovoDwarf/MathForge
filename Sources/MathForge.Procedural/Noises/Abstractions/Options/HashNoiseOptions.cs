using System.Numerics;
using MathForge.Hashing.Abstractions;
using MathForge.Hashing.Functions;

namespace MathForge.Noises.Abstractions.Options;

public record HashNoiseOptions<T> : SeedNoiseOptions<T> 
	where T : IFloatingPointIeee754<T>
{
	public IHash64 Hash { get; init; } = SplitMix64Hash.Instance;
}