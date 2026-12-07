using System.Numerics;

namespace MathForge.Abstractions;

public interface IMixedDistribution<T> : IUnivariateDistribution<T, T>
	where T : IFloatingPointIeee754<T>
{
	public T ContinuousDensity(T x);

	public T ProbabilityMass(T x);
}