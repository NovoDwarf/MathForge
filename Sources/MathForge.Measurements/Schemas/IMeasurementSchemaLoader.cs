using System.Numerics;

namespace MathForge.Measurements.Schemas;

public interface IMeasurementSchemaLoader<T> where T : INumber<T>
{
	public MeasurementCatalog<T> Load(MeasurementSchema schema);
}