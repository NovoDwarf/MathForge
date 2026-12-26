using System.Numerics;

namespace MathForge.Abstractions;

/// <summary>Provides the density and log density of a continuous random variable.</summary>
/// <typeparam name="T">Numeric type used to represent the distribution values.</typeparam>
public interface IContinuousDistribution<T> : IUnivariateDistribution<T, T> where T : IFloatingPointIeee754<T>
{
	/// <summary>Evaluates the probability density at the supplied point.</summary>
	/// <param name="x">Outcome at which to evaluate the distribution.</param>
	public T ProbabilityDensity(T x);

	/// <summary>Returns the natural logarithm of the density at the supplied point.</summary>
	/// <param name="x">Outcome at which to evaluate the distribution.</param>
	public T LogProbabilityDensity(T x) => T.Log(ProbabilityDensity(x));
}