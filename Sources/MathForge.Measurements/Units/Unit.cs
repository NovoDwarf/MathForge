using System.Numerics;
using MathForge.Measurements.Dimensions;

namespace MathForge.Measurements.Units;

public sealed class Unit<T> where T : INumber<T>
{
	public required string Id { get; init; }
	
	public required string DisplayName { get; init; }

	public required string QuantityId { get; init; }
	
	public required string SystemId { get; init; }

	public Dimension? Dimension { get; init; }

	public bool AllowPrefixes { get; init; }

	public T Factor { get; init; } = T.One;
	
	public T Offset { get; init; } = T.Zero;
}