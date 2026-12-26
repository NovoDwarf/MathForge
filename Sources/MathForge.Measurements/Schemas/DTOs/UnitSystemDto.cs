namespace MathForge.Measurements.Schemas.DTOs;

/// <summary>Stores the identifier and display name of a measurement system in a schema.</summary>
public sealed class UnitSystemDto
{
	/// <summary>Gets the identifier used to reference this definition in a catalog.</summary>
	public string Id { get; init; }  = string.Empty;
	/// <summary>Gets the human-readable label of the definition.</summary>
	public string DisplayName { get; init; }  = string.Empty;
}