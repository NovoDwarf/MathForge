using MathForge.Measurements.Schemas.DTOs;

namespace MathForge.Measurements.Schemas;

/// <summary>Describes the quantities, units, systems and prefixes used to populate a catalog.</summary>
public sealed class MeasurementSchema
{
	/// <summary>Gets the quantity definitions in this collection.</summary>
	public List<QuantityDto> Quantities { get; init; } = [];

	/// <summary>Gets the measurement system definitions.</summary>
	public List<UnitSystemDto> Systems { get; init; } = [];

	/// <summary>Gets the available unit definitions.</summary>
	public List<UnitDto> Units { get; init; } = [];

	/// <summary>Gets the available scale prefixes.</summary>
	public List<PrefixDto> Prefixes { get; init; } = [];
}