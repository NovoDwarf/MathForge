using System.Numerics;

namespace MathForge.Abstractions;

/// <summary>Separates the continuous density from the probability mass at individual points.</summary>
/// <typeparam name="T">Numeric type used to represent the distribution values.</typeparam>
public interface IMixedDistribution<T> : IUnivariateDistribution<T, T>
	where T : IFloatingPointIeee754<T>
{
	/// <summary>Evaluates the density of the continuous component only.</summary>
	/// <param name="x">Outcome at which to evaluate the distribution.</param>
	public T ContinuousDensity(T x);

	/// <summary>Returns the probability assigned to exactly the supplied outcome.</summary>
	/// <param name="x">Outcome at which to evaluate the distribution.</param>
	public T ProbabilityMass(T x);
}