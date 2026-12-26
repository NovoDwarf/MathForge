using System.Numerics;

namespace MathForge.Abstractions;

/// <summary>Combines integer probability masses with cumulative probabilities and quantiles.</summary>
/// <typeparam name="TInteger">Integer representation of discrete values.</typeparam>
/// <typeparam name="TReal">Floating-point type for probabilities and statistics.</typeparam>
public interface IDiscreteUnivariateDistribution<TInteger, TReal> : IDiscreteDistribution<TInteger, TReal>, IUnivariateDistribution<TInteger, TReal>
	where TInteger : IBinaryInteger<TInteger>
	where TReal : IFloatingPointIeee754<TReal>;