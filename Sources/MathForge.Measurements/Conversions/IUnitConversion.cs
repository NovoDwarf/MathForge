using System.Numerics;

namespace MathForge.Measurements.Conversions;

public interface IUnitConversion<T> where T : INumber<T>
{
	public T ToCanonical(T value);

	public T FromCanonical(T value);
}