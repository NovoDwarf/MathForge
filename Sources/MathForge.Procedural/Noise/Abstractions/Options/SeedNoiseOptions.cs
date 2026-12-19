using System.Numerics;
using MathForge.Random.Abstractions;
using MathForge.Random.Seeding;

namespace MathForge.Noise.Abstractions.Options;

public abstract record SeedNoiseOptions<T> : ScalarNoiseOptions<T> where T : IFloatingPointIeee754<T>
{
	public IRandom? Random { get; init; }

	public ulong? Seed { get; init; }

	public ulong ResolveSeed()
	{
		return Seed
		       ?? Random?.NextUInt64()
		       ?? RandomSeed.Create64();
	}
}