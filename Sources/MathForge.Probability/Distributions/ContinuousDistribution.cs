using System.Numerics;
using MathForge.Abstractions;
using MathForge.Intervals;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions;

public abstract class ContinuousDistribution<T> : Distribution<T>, IContinuousDistribution<T>
	where T : IFloatingPointIeee754<T>
{
	public virtual T Median => Quantile(Fractions<T>.Half);

	public override T Sample(IRandom random)
	{
		ArgumentNullException.ThrowIfNull(random);

		return Quantile(random.NextFloatingPoint<T>());
	}
	
	public abstract T Quantile(T p);

	public abstract T ProbabilityDensity(T x);

	public abstract T CumulativeDistribution(T x);

	public virtual T LogCumulativeDistribution(T x) => T.Log(CumulativeDistribution(x));
	
	public virtual T LogProbabilityDensity(T x) => T.Log(ProbabilityDensity(x));

	protected static void ValidateProbability(T p)
	{
		MathArgumentException.ThrowIfNotFinite(p);
		MathArgumentException.ThrowIfNotInRange(p, Interval.Closed(T.Zero, T.One));
	}
}