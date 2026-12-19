using System.Numerics;

namespace MathForge.Abstractions;

public interface IContinuousDistribution<T> : IUnivariateDistribution<T, T> where T : IFloatingPointIeee754<T>
{
	public T ProbabilityDensity(T x);

	public T LogProbabilityDensity(T x) => T.Log(ProbabilityDensity(x));
}