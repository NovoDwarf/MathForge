using System.Numerics;

namespace MathForge.Measurements.Conversions;

/// <summary>Converts numeric values between a unit and its quantity's canonical unit.</summary>
/// <typeparam name="T">Numeric representation of the measured values.</typeparam>
public interface IUnitConversion<T> where T : INumber<T>
{
	/// <summary>Converts a value expressed in this unit to the canonical unit.</summary>
	public T ToCanonical(T value);

	/// <summary>Converts a canonical value back to this unit.</summary>
	public T FromCanonical(T value);
}