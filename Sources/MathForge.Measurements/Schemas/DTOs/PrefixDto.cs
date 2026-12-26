namespace MathForge.Measurements.Schemas.DTOs;

/// <summary>Stores a prefix definition for schema serialization.</summary>
public sealed class PrefixDto
{
	/// <summary>Gets the identifier used to reference this definition in a catalog.</summary>
	public string Id { get; init; } = string.Empty;

	/// <summary>Gets the human-readable label of the definition.</summary>
	public string DisplayName { get; init; } = string.Empty;

	/// <summary>Gets the exponent of ten represented by the prefix.</summary>
	public int Power { get; init; } = 0;
}