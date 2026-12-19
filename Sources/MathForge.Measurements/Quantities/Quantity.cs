using MathForge.Measurements.Dimensions;

namespace MathForge.Measurements.Quantities;

public sealed class Quantity
{
	public required string Id { get; init; }

	public required string DisplayName { get; init; }

	public required string CanonicalUnitId { get; init; }

	public required Dimension Dimension { get; init; }
}