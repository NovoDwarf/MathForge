namespace MathForge.Measurements.Schemas.DTOs;

/// <summary>Stores unit identifiers, conversion parameters and prefix policy for schema serialization.</summary>
public sealed class UnitDto
{
	/// <summary>Gets the identifier used to reference this definition in a catalog.</summary>
	public string Id { get; init; } = string.Empty;

	/// <summary>Gets the human-readable label of the definition.</summary>
	public string DisplayName { get; init; } = string.Empty;

	/// <summary>Gets the identifier of the quantity measured by this unit.</summary>
	public string QuantityId { get; init; } = string.Empty;

	/// <summary>Gets the identifier of the measurement system containing the unit.</summary>
	public string SystemId { get; init; } = string.Empty;

	/// <summary>Gets the multiplier applied before any canonical offset.</summary>
	public double Factor { get; init; } = 0;

	/// <summary>Returns the point translated by the supplied coordinate deltas.</summary>
	public double Offset { get; init; } = 0;

	/// <summary>Indicates whether a scale prefix may be applied to this unit.</summary>
	public bool AllowPrefixes { get; init; } = true;
}