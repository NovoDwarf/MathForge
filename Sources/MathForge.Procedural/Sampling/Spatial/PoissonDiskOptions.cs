using System.Numerics;

namespace MathForge.Sampling.Spatial;

/// <summary>Configures poisson disk.</summary>
/// <typeparam name="T">Numeric representation of sampling coordinates and values.</typeparam>
public sealed record PoissonDiskOptions<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Gets the horizontal extent of the sampling domain.</summary>
	public required T Width { get; init; }

	/// <summary>Gets the vertical extent of the sampling domain.</summary>
	public required T Height { get; init; }

	/// <summary>Gets the minimum permitted distance between accepted points.</summary>
	public required T Radius { get; init; }

	/// <summary>Gets the candidate budget before an active point is retired.</summary>
	public int MaxAttempts { get; init; } = 30;

	/// <summary>Gets the seed used to reproduce the sequence.</summary>
	public ulong? Seed { get; init; }
}