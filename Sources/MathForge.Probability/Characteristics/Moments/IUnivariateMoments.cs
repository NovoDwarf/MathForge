using System.Numerics;

namespace MathForge.Characteristics.Moments;

/// <summary>Exposes the location, dispersion and shape of a scalar probability law.</summary>
/// <typeparam name="T">Numeric type used to represent the distribution values.</typeparam>
public interface IUnivariateMoments<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Gets the expected value of the random variable.</summary>
	public T Mean { get; }

	/// <summary>Gets the expected squared deviation from the mean.</summary>
	public T Variance { get; }

	/// <summary>Returns the square root of the variance.</summary>
	public T StandardDeviation => T.Sqrt(Variance);

	/// <summary>Gets the third standardized moment, undefined for zero variance.</summary>
	public T Skewness { get; }

	/// <summary>Gets the fourth standardized moment minus three.</summary>
	public T ExcessKurtosis { get; }
}