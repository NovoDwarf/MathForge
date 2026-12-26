using System.Numerics;

namespace MathForge.Characteristics.Quantiles;

/// <summary>Exposes the quartiles and central spread of a probability distribution.</summary>
/// <typeparam name="T">Numeric type used to represent the distribution values.</typeparam>
public interface IQuartiles<T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Gets the quantile at probability 0.25.</summary>
	public T FirstQuartile { get; }

	/// <summary>Gets the quantile at cumulative probability one half.</summary>
	public T Median { get; }

	/// <summary>Gets the quantile at probability 0.75.</summary>
	public T ThirdQuartile { get; }

	/// <summary>Gets the difference between the third and first quartiles.</summary>
	public T InterquartileRange => ThirdQuartile - FirstQuartile;
}