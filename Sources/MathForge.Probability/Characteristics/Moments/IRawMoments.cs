using System.Numerics;

namespace MathForge.Characteristics.Moments;

/// <summary>Provides moments about zero, the expectations of powers of a random variable.</summary>
/// <typeparam name="T">Numeric type used to represent the distribution values.</typeparam>
public interface IRawMoments<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Returns the expected value of the random variable raised to the requested power.</summary>
	/// <param name="order">Order of the requested statistic.</param>
	public T RawMoment(int order);
}