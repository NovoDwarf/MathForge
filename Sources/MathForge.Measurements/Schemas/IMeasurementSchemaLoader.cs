using System.Numerics;

namespace MathForge.Measurements.Schemas;

/// <summary>Builds a typed measurement catalog from a schema.</summary>
/// <typeparam name="T">Numeric representation of the measured values.</typeparam>
public interface IMeasurementSchemaLoader<T> where T : INumber<T>
{
	/// <summary>Builds the measurement catalog from the supplied schema.</summary>
	public MeasurementCatalog<T> Load(MeasurementSchema schema);
}