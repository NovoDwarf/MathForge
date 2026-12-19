using MathForge.Measurements.Schemas.DTOs;

namespace MathForge.Measurements.Schemas;

public sealed class MeasurementSchema
{
	public List<QuantityDto> Quantities { get; init; } = [];

	public List<UnitSystemDto> Systems { get; init; } = [];

	public List<UnitDto> Units { get; init; } = [];

	public List<PrefixDto> Prefixes { get; init; } = [];
}