using System.Numerics;

namespace MathForge.Abstractions;

public interface IUnivariateDistribution<TValue, TReal> : IDistribution<TValue>
	where TValue : IComparable<TValue>
	where TReal : IFloatingPointIeee754<TReal>
{
	public TReal CumulativeDistribution(TValue x);
	
	public TReal LogCumulativeDistribution(TValue x);
	
	public TValue Quantile(TReal p);
}