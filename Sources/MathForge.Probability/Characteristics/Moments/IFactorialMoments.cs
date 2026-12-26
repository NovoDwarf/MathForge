using System.Numerics;

namespace MathForge.Characteristics.Moments;

/// <summary>Provides expectations of falling factorials of a random variable.</summary>
/// <typeparam name="T">Numeric type used to represent the distribution values.</typeparam>
public interface IFactorialMoments<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Returns the expected falling factorial of the specified order.</summary>
	/// <param name="order">Order of the requested statistic.</param>
	public T FactorialMoment(int order);
}