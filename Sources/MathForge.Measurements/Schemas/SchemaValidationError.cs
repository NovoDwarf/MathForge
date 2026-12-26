namespace MathForge.Measurements.Schemas;

/// <summary>Identifies a validation failure and its location within a measurement schema.</summary>
/// <param name="Code">Machine-readable validation rule identifier.</param>
/// <param name="Path">Location of the invalid schema entry.</param>
/// <param name="Message">Description of the failed validation rule.</param>
public sealed record SchemaValidationError(
	string Code,
	string Path,
	string Message);