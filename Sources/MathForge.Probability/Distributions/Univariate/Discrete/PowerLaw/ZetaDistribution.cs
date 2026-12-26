using System.Numerics;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.PowerLaw;

/// <summary>Represents the zeta distribution on positive integers.</summary>
/// <typeparam name="TInteger">The integer type representing outcomes.</typeparam>
/// <typeparam name="TReal">The floating-point type for probabilities and characteristics.</typeparam>
[Categories("Distributions", "Univariate", "Discrete", "Infinite")]
public sealed class ZetaDistribution<TInteger, TReal> : DiscreteDistribution<TInteger, TReal>,
	IUnivariateMoments<TReal>,
	IMode<TInteger>,
	IRawMoments<TReal>,
	ILowerBoundedSupport<TInteger>,
	IDiscreteHazardFunction<TInteger, TReal>,
	ISupport<TInteger>
	where TInteger : IBinaryInteger<TInteger>
	where TReal : IFloatingPointIeee754<TReal>
{
	private readonly ZetaFunctions<TInteger, TReal> _functions;

	/// <summary>Initializes the default parameters.</summary>
	public ZetaDistribution() : this(Numbers<TReal>.Two) { }

	/// <summary>Initializes the zeta distribution on positive integers.</summary>
	public ZetaDistribution(TReal s)
	{
		MathGuard.ThrowIfNotFinite(s);
		MathGuard.ThrowIfLessThanOrEqual(s, TReal.One);

		S = s;

		_functions = new ZetaFunctions<TInteger, TReal>(s);
	}

	/// <summary>The power law exponent.</summary>
	public TReal S { get; }

	/// <summary>The normalizing constant.</summary>
	public TReal NormalizationConstant => _functions.NormalizationConstant;

	#region Classification

	/// <summary>Whether the mean is finite.</summary>
	public bool HasFiniteMean => _functions.HasFiniteMean;

	/// <summary>Whether the variance is finite.</summary>
	public bool HasFiniteVariance => _functions.HasFiniteVariance;

	/// <summary>Whether the skewness is finite.</summary>
	public bool HasFiniteSkewness => _functions.HasFiniteSkewness;

	/// <summary>Whether the excess kurtosis is finite.</summary>
	public bool HasFiniteExcessKurtosis => _functions.HasFiniteExcessKurtosis;

	#endregion

	#region Support

	/// <summary>The lower support bound.</summary>
	public TInteger Minimum => TInteger.One;

	/// <summary>Checks whether the value belongs to the support.</summary>
	[Pure]
	public bool Contains(TInteger value) => value >= Minimum;

	#endregion

	#region Characteristics

	/// <summary>A point at which the density or mass is maximal.</summary>
	public TInteger Mode => TInteger.One;

	/// <summary>The expected value.</summary>
	public TReal Mean => _functions.Mean;

	/// <summary>The second central moment.</summary>
	public TReal Variance => _functions.Variance;

	/// <summary>The square root of the variance.</summary>
	public TReal StandardDeviation => _functions.StandardDeviation;

	/// <summary>The third standardized moment.</summary>
	public TReal Skewness => _functions.Skewness;

	/// <summary>The fourth standardized moment minus three.</summary>
	public TReal ExcessKurtosis => _functions.ExcessKurtosis;

	#endregion

	/// <inheritdoc />
	public override TInteger Sample(IRandom random) => ZetaSampler<TReal>.Sample<TInteger>(random, S);

	#region Probability Functions

	/// <inheritdoc />
	[Pure]
	public override TReal ProbabilityMass(TInteger x)
		=> _functions.ProbabilityMass(x);

	/// <inheritdoc />
	[Pure]
	public override TReal LogProbabilityMass(TInteger x)
		=> _functions.LogProbabilityMass(x);

	/// <inheritdoc />
	[Pure]
	public override TReal CumulativeDistribution(TInteger x)
		=> _functions.CumulativeDistribution(x);

	/// <inheritdoc />
	[Pure]
	public override TReal LogCumulativeDistribution(TInteger x)
	{
		var cdf = CumulativeDistribution(x);
		return NumericUtils.LessThanOrEqual(cdf, Fractions<TReal>.Half) ? TReal.Log(cdf) : TReal.LogP1(-SurvivalFunction(x));
	}

	#endregion

	/// <inheritdoc />
	[Pure]
	public override TInteger Quantile(TReal p)
	{
		ValidateProbability(p);
		return _functions.Quantile(p);
	}

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public TReal SurvivalFunction(TInteger x)
		=> _functions.SurvivalFunction(x);

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public TReal LogSurvivalFunction(TInteger x)
		=> _functions.LogSurvivalFunction(x);

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public TReal HazardFunction(TInteger x)
		=> TReal.Exp(LogHazardFunction(x));

	/// <summary>Calculates the natural logarithm of the hazard function.</summary>
	[Pure]
	public TReal LogHazardFunction(TInteger x)
	{
		if (!Contains(x))
			return TReal.NaN;

		if (x == Minimum)
			return LogProbabilityMass(x);

		return DiscreteProbability.LogHazard(LogProbabilityMass(x), LogSurvivalFunction(x - TInteger.One));
	}

	#endregion

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public TReal RawMoment(int order)
		=> _functions.RawMoment(order);

	#region Object Methods

	/// <inheritdoc />
	[Pure]
	public override string ToString()
		=> $"Zeta Distribution [S = {S}]";

	/// <inheritdoc />
	[Pure]
	public override bool Equals(object? obj)
		=> obj is ZetaDistribution<TInteger, TReal> other && S.Equals(other.S);

	/// <inheritdoc />
	[Pure]
	public override int GetHashCode()
		=> HashCode.Combine(typeof(ZetaDistribution<TInteger, TReal>), S);

	#endregion
}
