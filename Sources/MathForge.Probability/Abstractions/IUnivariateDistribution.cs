using System.Numerics;

namespace MathForge.Abstractions;

/// <summary>Provides cumulative probabilities and quantiles for a single random variable.</summary>
/// <typeparam name="TValue">Type of an outcome.</typeparam>
/// <typeparam name="TReal">Floating-point type for probabilities and statistics.</typeparam>
public interface IUnivariateDistribution<TValue, TReal> : IDistribution<TValue>
	where TValue : IComparable<TValue>
	where TReal : IFloatingPointIeee754<TReal>
{
	/// <summary>Returns the probability of an outcome less than or equal to the argument.</summary>
	/// <param name="x">Outcome at which to evaluate the distribution.</param>
	public TReal CumulativeDistribution(TValue x);
	
	/// <summary>Returns the natural logarithm of the cumulative probability.</summary>
	/// <param name="x">Outcome at which to evaluate the distribution.</param>
	public TReal LogCumulativeDistribution(TValue x);
	
	/// <summary>Returns the quantile corresponding to the supplied cumulative probability.</summary>
	/// <param name="p">Cumulative probability in the closed interval [0, 1].</param>
	public TValue Quantile(TReal p);
}