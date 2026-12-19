using System.Numerics;

namespace MathForge.Sampling.Spatial;

public sealed record PoissonDiskOptions<T> where T : IFloatingPointIeee754<T>
{
	public required T Width { get; init; }

	public required T Height { get; init; }

	public required T Radius { get; init; }

	public int MaxAttempts { get; init; } = 30;

	public ulong? Seed { get; init; }
}