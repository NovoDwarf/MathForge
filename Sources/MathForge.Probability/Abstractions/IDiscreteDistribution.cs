using System.Numerics;

namespace MathForge.Abstractions;

public interface IDiscreteDistribution<TValue, TReal> : IDistribution<TValue>
	where TReal : IFloatingPointIeee754<TReal>
{
	public TReal ProbabilityMass(TValue x);

	public TReal LogProbabilityMass(TValue x) => TReal.Log(ProbabilityMass(x));
}