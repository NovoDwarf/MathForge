using System.Numerics;
using MathForge.Abstractions;
using MathForge.Intervals;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions;

public abstract class DiscreteDistribution<TInteger, TReal> : Distribution<TInteger>, IDiscreteUnivariateDistribution<TInteger, TReal>
	where TInteger : IBinaryInteger<TInteger>
	where TReal : IFloatingPointIeee754<TReal>
{
	public virtual TInteger Median => Quantile(Fractions<TReal>.Half);

	public override TInteger Sample(IRandom random)
	{
		ArgumentNullException.ThrowIfNull(random);

		return Quantile(random.NextFloatingPoint<TReal>());
	}

	public abstract TInteger Quantile(TReal p);

	public abstract TReal ProbabilityMass(TInteger x);

	public virtual TReal LogProbabilityMass(TInteger x) => TReal.Log(ProbabilityMass(x));

	public abstract TReal CumulativeDistribution(TInteger x);

	public virtual TReal LogCumulativeDistribution(TInteger x) => TReal.Log(CumulativeDistribution(x));
	
	protected static void ValidateProbability(TReal p)
	{
		MathArgumentException.ThrowIfNotFinite(p);
		MathArgumentException.ThrowIfNotInRange(p, Interval.Closed(TReal.Zero, TReal.One));
	}
}