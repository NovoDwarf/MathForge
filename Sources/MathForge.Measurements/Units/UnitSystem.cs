namespace MathForge.Measurements.Units;

/// <summary>Identifies a named system of measurement units.</summary>
public sealed class UnitSystem
{
	/// <summary>Gets the identifier used to reference this definition in a catalog.</summary>
	public required string Id { get; init; }
	
	/// <summary>Gets the human-readable label of the definition.</summary>
	public required string DisplayName { get; init; }
}