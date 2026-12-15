using System.Numerics;
using MathForge.Noise.Abstractions.Options;

namespace MathForge.Noise.Cellular;

public sealed record CellularNoiseOptions<T> : HashNoiseOptions<T>
	where T : IFloatingPointIeee754<T>
{
	public CellularDistance Distance { get; init; } = CellularDistance.Euclidean;

	public CellularType Type { get; init; } = CellularType.F1;

	public T Jitter { get; init; } = T.One;
}