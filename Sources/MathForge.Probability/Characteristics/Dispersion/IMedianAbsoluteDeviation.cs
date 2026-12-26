using System.Numerics;

namespace MathForge.Characteristics.Dispersion;

/// <summary>Provides the median distance from the distribution median.</summary>
/// <typeparam name="T">Numeric type used to represent the distribution values.</typeparam>
public interface IMedianAbsoluteDeviation<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Gets the median absolute distance from the distribution median.</summary>
	public T MedianAbsoluteDeviation { get; }
}