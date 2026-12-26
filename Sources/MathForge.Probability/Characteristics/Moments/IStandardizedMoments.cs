using System.Numerics;

namespace MathForge.Characteristics.Moments;

/// <summary>Provides moments after centering and scaling to unit variance.</summary>
/// <typeparam name="T">Numeric type used to represent the distribution values.</typeparam>
public interface IStandardizedMoments<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Returns the central moment divided by the standard deviation raised to the same order.</summary>
	/// <param name="order">Order of the requested statistic.</param>
	public T StandardizedMoment(int order);
}