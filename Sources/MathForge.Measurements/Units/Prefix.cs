namespace MathForge.Measurements.Units;


/// <summary>Describes a decimal scale prefix and its display name.</summary>
public sealed class Prefix
{
	/// <summary>Gets the identifier used to reference this definition in a catalog.</summary>
	public string Id { get; init; } = string.Empty;

	/// <summary>Gets the exponent of ten represented by the prefix.</summary>
	public int Power { get; init; }

	/// <summary>Gets the human-readable label of the definition.</summary>
	public string DisplayName { get; init; } = string.Empty;
}