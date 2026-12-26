using MathForge.Measurements.Dimensions;

namespace MathForge.Measurements.Quantities;

/// <summary>Describes a measurable quantity, its dimension and its canonical unit.</summary>
public sealed class Quantity
{
	/// <summary>Gets the identifier used to reference this definition in a catalog.</summary>
	public required string Id { get; init; }

	/// <summary>Gets the human-readable label of the definition.</summary>
	public required string DisplayName { get; init; }

	/// <summary>Gets the unit identifier used as the conversion reference.</summary>
	public required string CanonicalUnitId { get; init; }

	/// <summary>Gets the base-dimension exponents describing this quantity.</summary>
	public required Dimension Dimension { get; init; }
}