using System.Numerics;
using MathForge.Noise.Abstractions.Options;

namespace MathForge.Noise.Cellular;

/// <summary>Configures cellular noise.</summary>
/// <typeparam name="T">Numeric representation of sampling coordinates and values.</typeparam>
public sealed record CellularNoiseOptions<T> : HashNoiseOptions<T>
	where T : IFloatingPointIeee754<T>
{
	/// <summary>Gets the metric used to rank feature points.</summary>
	public CellularDistance Distance { get; init; } = CellularDistance.Euclidean;

	/// <summary>Selects the cellular feature used for the sample.</summary>
	public CellularType Type { get; init; } = CellularType.F1;

	/// <summary>Gets the amount of displacement of feature points within their cells.</summary>
	public T Jitter { get; init; } = T.One;
}