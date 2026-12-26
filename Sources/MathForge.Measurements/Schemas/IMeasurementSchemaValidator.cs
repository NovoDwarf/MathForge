namespace MathForge.Measurements.Schemas;

/// <summary>Checks definitions and references in a measurement schema.</summary>
public interface IMeasurementSchemaValidator
{
	/// <summary>Returns the validation errors found in the measurement schema.</summary>
	public IReadOnlyList<SchemaValidationError> Validate(MeasurementSchema schema);
}