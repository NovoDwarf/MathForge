using System.Numerics;

namespace MathForge.Characteristics.Moments;

/// <summary>Provides cumulants by order, starting with the mean and variance.</summary>
/// <typeparam name="T">Numeric type used to represent the distribution values.</typeparam>
public interface ICumulants<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Returns the cumulant of the specified order.</summary>
	/// <param name="order">Order of the requested statistic.</param>
	public T Cumulant(int order);
}