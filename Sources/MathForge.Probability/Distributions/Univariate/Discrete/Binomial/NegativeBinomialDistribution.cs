using System.Numerics;

namespace MathForge.Distributions.Univariate.Discrete.Binomial;

public class NegativeBinomialDistribution<TInteger, TReal> : DiscreteDistribution<TInteger, TReal>
	where TInteger : IBinaryInteger<TInteger> 
	where TReal : IFloatingPointIeee754<TReal>
{
	public NegativeBinomialDistribution(object shape, object probability)
	{
		throw new NotImplementedException();
	}

	public override TReal CumulativeDistribution(TInteger x)
	{
		throw new NotImplementedException();
	}

	public override TInteger Quantile(TReal p)
	{
		throw new NotImplementedException();
	}

	public override TReal ProbabilityMass(TInteger x)
	{
		throw new NotImplementedException();
	}
}