using System.Numerics;
using MathForge.Abstractions;
using MathForge.Numerics.Constants;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions;

public abstract class ContinuousDistribution<T> : Distribution<T>, IContinuousDistribution<T>
	where T : IFloatingPointIeee754<T>
{
	public virtual T Median => Quantile(Numbers<T>.Half);

	public override T Sample(IRandom random)
	{
		ArgumentNullException.ThrowIfNull(random);

		return Quantile(random.NextFloatingPoint<T>());
	}
	
	public abstract T Quantile(T p);

	public abstract T ProbabilityDensity(T x);

	public abstract T CumulativeDistribution(T x);
	
	public virtual T LogProbabilityDensity(T x) => T.Log(ProbabilityDensity(x));

	protected static void ValidateProbability(T p)
	{
		if (!T.IsFinite(p) || p < T.Zero || p > T.One)
			throw new ArgumentOutOfRangeException(nameof(p));
	}
}