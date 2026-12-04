using System.Numerics;

namespace MathForge.Noises.Abstractions.Options;

public record HashNoiseOptions<T> : SeedNoiseOptions<T> 
	where T : IFloatingPointIeee754<T>
{
	public IHash64 Hash { get; init; } = SplitMixHash.Instance;
}