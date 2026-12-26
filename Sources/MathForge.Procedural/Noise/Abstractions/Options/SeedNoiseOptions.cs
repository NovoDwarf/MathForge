using System.Numerics;
using MathForge.Random.Abstractions;
using MathForge.Random.Seeding;

namespace MathForge.Noise.Abstractions.Options;

/// <summary>Specifies a fixed seed or a random source for noise generation.</summary>
/// <typeparam name="T">Numeric representation of sampling coordinates and values.</typeparam>
public abstract record SeedNoiseOptions<T> : ScalarNoiseOptions<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Gets the random stream used to initialize the noise source.</summary>
	public IRandom? Random { get; init; }

	/// <summary>Gets the seed used to reproduce the sequence.</summary>
	public ulong? Seed { get; init; }

	/// <summary>Obtains the initialization seed from the configured seed sources.</summary>
	public ulong ResolveSeed()
	{
		return Seed
		       ?? Random?.NextUInt64()
		       ?? RandomSeed.Create64();
	}
}