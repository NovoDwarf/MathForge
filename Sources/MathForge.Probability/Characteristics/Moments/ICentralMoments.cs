using System.Numerics;

namespace MathForge.Characteristics.Moments;

/// <summary>Provides moments of the deviation from the mean.</summary>
/// <typeparam name="T">Numeric type used to represent the distribution values.</typeparam>
public interface ICentralMoments<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Returns the expected power of the deviation from the mean for the requested order.</summary>
	/// <param name="order">Order of the requested statistic.</param>
	public T CentralMoment(int order);
}