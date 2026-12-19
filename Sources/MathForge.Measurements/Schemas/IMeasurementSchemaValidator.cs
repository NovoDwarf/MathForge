namespace MathForge.Measurements.Schemas;

public interface IMeasurementSchemaValidator
{
	public IReadOnlyList<SchemaValidationError> Validate(MeasurementSchema schema);
}