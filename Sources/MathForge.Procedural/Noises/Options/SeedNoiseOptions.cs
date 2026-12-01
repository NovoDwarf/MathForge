using System.Numerics;
using MathForge.Random.Abstractions;
using MathForge.Random.Generators;

namespace MathForge.Noises.Options;

public abstract record SeedNoiseOptions<T> : BaseNoiseOptions<T>
	where T : IFloatingPointIeee754<T>
{
	public IRandom Random { get; init; } = new SplitMix64();

	public long Seed { get; init; } = -1;

	public long ResolveSeed()
	{
		return Seed == -1
			? unchecked((long)Random.NextUInt64())
			: Seed;
	}
}