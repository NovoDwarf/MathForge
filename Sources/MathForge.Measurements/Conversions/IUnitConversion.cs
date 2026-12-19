using System.Numerics;

namespace MathForge.Measurements.Conversions;

public interface IUnitConversion<T> where T : INumber<T>
{
	T ToCanonical(T value);

	T FromCanonical(T value);
}