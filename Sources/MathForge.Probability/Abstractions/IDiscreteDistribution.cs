using System.Numerics;

namespace MathForge.Abstractions;

/// <summary>Provides the probability mass and its logarithm for discrete outcomes.</summary>
/// <typeparam name="TValue">Type of an outcome.</typeparam>
/// <typeparam name="TReal">Floating-point type for probabilities and statistics.</typeparam>
public interface IDiscreteDistribution<TValue, TReal> : IDistribution<TValue>
	where TReal : IFloatingPointIeee754<TReal>
{
	/// <summary>Returns the probability assigned to exactly the supplied outcome.</summary>
	/// <param name="x">Outcome at which to evaluate the distribution.</param>
	public TReal ProbabilityMass(TValue x);

	/// <summary>Returns the natural logarithm of the point mass, or negative infinity for zero mass.</summary>
	/// <param name="x">Outcome at which to evaluate the distribution.</param>
	public TReal LogProbabilityMass(TValue x) => TReal.Log(ProbabilityMass(x));
}