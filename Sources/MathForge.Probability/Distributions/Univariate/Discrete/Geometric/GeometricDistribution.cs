using System.Numerics;
using MathForge.Characteristics.GeneratingFunctions;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Numerics.Constants;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.Geometric;

/// <summary>Represents the number of trials up to and including the first success.</summary>
/// <typeparam name="TInteger">The integer type representing outcomes.</typeparam>
/// <typeparam name="TReal">The floating-point type for probabilities and characteristics.</typeparam>
[Categories("Distributions", "Univariate", "Discrete", "Infinite")]
public sealed class GeometricDistribution<TInteger, TReal> : DiscreteDistribution<TInteger, TReal>,
	IUnivariateMoments<TReal>,
	IMode<TInteger>,
	ILowerBoundedSupport<TInteger>,
	IDiscreteHazardFunction<TInteger, TReal>,
	IProbabilityGeneratingFunction<TReal>,
	ICumulants<TReal>,
	IFactorialMoments<TReal>,
	ISupport<TInteger>
	where TInteger : IBinaryInteger<TInteger>
	where TReal : IFloatingPointIeee754<TReal>
{
	private readonly GeometricFunctions<TInteger, TReal> _functions;
	
	/// <summary>Initializes the default parameters.</summary>
	public GeometricDistribution() : this(Fractions<TReal>.Half) { }

	/// <summary>Initializes the number of trials up to and including the first success.</summary>
	public GeometricDistribution(TReal probability)
	{
		_functions = new GeometricFunctions<TInteger, TReal>(probability);
	}
	
	/// <summary>The probability parameter.</summary>
	public TReal Probability => _functions.P;

	/// <summary>The success probability.</summary>
	public TReal P => Probability;

	/// <summary>The complementary probability.</summary>
	public TReal Q => _functions.Q;

	/// <summary>Whether all probability is concentrated at one value.</summary>
	public bool IsDegenerate => _functions.IsDegenerate;

	#region Support

	/// <summary>The lower support bound.</summary>
	public TInteger Minimum => TInteger.One;

	/// <summary>Checks whether the value belongs to the support.</summary>
	[Pure]
	public bool Contains(TInteger value) => value >= Minimum && (!IsDegenerate || value == Minimum);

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
	public override TInteger Sample(IRandom random)
		=> GeometricSampler.Sample<TInteger, TReal>(random, P);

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
		=> _functions.LogCumulativeDistribution(x);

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
		=> Contains(x) ? TReal.Log(P) : TReal.NaN;

	#endregion

	#region Factorial Moments

	/// <summary>Calculates the falling factorial moment of the specified order.</summary>
	[Pure]
	public TReal FactorialMoment(int order) => _functions.FactorialMoment(order);

	/// <summary>Calculates the natural logarithm of the factorial moment.</summary>
	[Pure]
	public TReal LogFactorialMoment(int order) => _functions.LogFactorialMoment(order);

	#endregion

	/// <summary>Calculates the cumulant of the specified order.</summary>
	[Pure]
	public TReal Cumulant(int order)
		=> _functions.Cumulant(order);

	/// <summary>Evaluates the expectation of z raised to the random count.</summary>
	[Pure]
	public TReal ProbabilityGeneratingFunction(TReal z)
		=> _functions.ProbabilityGeneratingFunction(z);

	#region Object Methods

	/// <inheritdoc />
	[Pure]
	public override string ToString()
		=> $"Geometric Distribution [Probability = {Probability}]";

	/// <inheritdoc />
	[Pure]
	public override bool Equals(object? obj)
		=> obj is GeometricDistribution<TInteger, TReal> other && Probability.Equals(other.Probability);

	/// <inheritdoc />
	[Pure]
	public override int GetHashCode()
		=> HashCode.Combine(typeof(GeometricDistribution<TInteger, TReal>), Probability);

	#endregion
}
