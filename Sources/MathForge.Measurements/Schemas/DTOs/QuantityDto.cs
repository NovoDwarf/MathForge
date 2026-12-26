namespace MathForge.Measurements.Schemas.DTOs;

/// <summary>Stores the dimension and canonical unit reference of a quantity in a schema.</summary>
public sealed class QuantityDto
{
	/// <summary>Gets the identifier used to reference this definition in a catalog.</summary>
	public string Id { get; init; } = string.Empty;

	/// <summary>Gets the human-readable label of the definition.</summary>
	public string DisplayName { get; init; } = string.Empty;

	/// <summary>Gets the unit identifier used as the conversion reference.</summary>
	public string CanonicalUnitId { get; init; }  = string.Empty;

	/// <summary>Gets the base-dimension exponents describing this quantity.</summary>
	public Dictionary<string, int> Dimension { get; init; } = new();
}