using System.Numerics;

namespace MathForge.Abstractions;

public interface IDiscreteUnivariateDistribution<TInteger, TReal> : IDiscreteDistribution<TInteger, TReal>, IUnivariateDistribution<TInteger, TReal>
	where TInteger : IBinaryInteger<TInteger>
	where TReal : IFloatingPointIeee754<TReal>;