namespace MathForge.Measurements.Schemas;

public sealed record SchemaValidationError(
	string Code,
	string Path,
	string Message);