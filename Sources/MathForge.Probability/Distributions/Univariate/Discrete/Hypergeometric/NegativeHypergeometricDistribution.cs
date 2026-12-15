using MathForge.Numerics.Constants;
using System.Numerics;
using MathForge.Characteristics.GeneratingFunctions;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Intervals;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.Hypergeometric;

/// <summary>Represents the number of failures before a target success count when sampling without replacement.</summary>
/// <typeparam name="TInteger">The integer type representing outcomes.</typeparam>
/// <typeparam name="TReal">The floating-point type for probabilities and characteristics.</typeparam>
[Categories("Distributions", "Univariate", "Discrete", "Finite")]
public sealed class NegativeHypergeometricDistribution<TInteger, TReal> :
	DiscreteDistribution<TInteger, TReal>,
	IUnivariateMoments<TReal>,
	IMultipleModes<TInteger>,
	IDiscreteIntervalSupport<TInteger>,
	IDiscreteHazardFunction<TInteger, TReal>,
	IFactorialMoments<TReal>,
	IProbabilityGeneratingFunction<TReal>
	where TInteger : IBinaryInteger<TInteger>
	where TReal : IFloatingPointIeee754<TReal>
{
	private readonly UnivariateMoments<double> _moments;
	
	private readonly long _successes;
	private readonly long _failures;
	private readonly long _requiredSuccesses;
	
	private readonly IReadOnlyList<TInteger> _modes;

	/// <summary>Initializes the default parameters.</summary>
	public NegativeHypergeometricDistribution() : this(TInteger.CreateChecked(5), TInteger.CreateChecked(15), TInteger.One) { }

	/// <summary>Initializes the number of failures before a target success count when sampling without replacement.</summary>
	public NegativeHypergeometricDistribution(TInteger successes, TInteger failures, TInteger requiredSuccesses)
	{
		MathArgumentException.ThrowIfLessThanOrEqual(successes, TInteger.Zero);
		MathArgumentException.ThrowIfLessThan(failures, TInteger.Zero);

		MathArgumentException.ThrowIfNegativeOrZero(requiredSuccesses);
		MathArgumentException.ThrowIfGreaterThan(requiredSuccesses, successes);

		Successes = successes;
		Failures = failures;
		RequiredSuccesses = requiredSuccesses;

		PopulationSize = checked(successes + failures);

		_successes = long.CreateChecked(successes);
		_failures = long.CreateChecked(failures);
		_requiredSuccesses = long.CreateChecked(requiredSuccesses);

		var population = checked(_successes + _failures);

		MathArgumentException.ThrowIfGreaterThan(population, Floats.DoubleMaxSafeInteger, nameof(failures), "Population exceeds the numerical backend limit.");

		_moments = NegativeHypergeometricFunctions.CalculateMoments<double>(_successes, _failures, _requiredSuccesses);
		_modes = Array.AsReadOnly(Array.ConvertAll(NegativeHypergeometricFunctions.GetModes(_successes, _failures, _requiredSuccesses), static k => TInteger.CreateChecked(k)));
	} 
	
	/// <summary>The number of successes in the population.</summary>
	public TInteger Successes { get; }

	/// <summary>The number of failures in the population.</summary>
	public TInteger Failures { get; }

	/// <summary>The success count that ends sampling.</summary>
	public TInteger RequiredSuccesses { get; }

	/// <summary>The number of items in the population.</summary>
	public TInteger PopulationSize { get; }

	/// <summary>The number of successes left after sampling.</summary>
	public TInteger RemainingSuccesses => Successes - RequiredSuccesses;
	
	#region Classification

	/// <summary>Whether all probability is concentrated at one value.</summary>
	public bool IsDegenerate => Failures == TInteger.Zero;

	/// <summary>Whether all supported values have the same density or mass.</summary>
	public bool IsUniform => Successes == TInteger.One;

	#endregion

	#region Support

	/// <summary>The lower support bound.</summary>
	public TInteger Minimum => TInteger.Zero;

	/// <summary>The upper support bound.</summary>
	public TInteger Maximum => Failures;

	/// <summary>The interval of possible values.</summary>
	public DiscreteInterval<TInteger> Support => DiscreteInterval.Closed(Minimum, Maximum);

	/// <summary>Checks whether the value belongs to the support.</summary>
	[Pure]
	public bool Contains(TInteger value) => value >= Minimum && value <= Maximum;

	#endregion

	#region Characteristics

	/// <summary>The expected value.</summary>
	public TReal Mean => TReal.CreateSaturating(_moments.Mean);

	/// <summary>The second central moment.</summary>
	public TReal Variance => TReal.CreateSaturating(_moments.Variance);

	/// <summary>The square root of the variance.</summary>
	public TReal StandardDeviation => TReal.CreateSaturating(_moments.StandardDeviation);

	/// <summary>The third standardized moment.</summary>
	public TReal Skewness => TReal.CreateSaturating(_moments.Skewness);

	/// <summary>The fourth standardized moment minus three.</summary>
	public TReal ExcessKurtosis => TReal.CreateSaturating(_moments.ExcessKurtosis);

	/// <summary>The locations of maximal probability mass.</summary>
	public IReadOnlyList<TInteger> Modes => _modes;

	#endregion

	/// <inheritdoc />
	public override TInteger Sample(IRandom random)
	{
		ArgumentNullException.ThrowIfNull(random);

		if (IsDegenerate)
			return TInteger.Zero;

		return TInteger.CreateChecked(NegativeHypergeometricSampler.Sample(random, _successes, _failures, _requiredSuccesses));
	}

	#region Probability Functions

	/// <inheritdoc />
	[Pure]
	public override TReal ProbabilityMass(TInteger x)
		=> TReal.CreateSaturating(NegativeHypergeometricFunctions.ProbabilityMass<double>(long.CreateSaturating(x), _successes, _failures, _requiredSuccesses));

	/// <inheritdoc />
	[Pure]
	public override TReal LogProbabilityMass(TInteger x)
		=> TReal.CreateSaturating(NegativeHypergeometricFunctions.LogProbabilityMass<double>(long.CreateSaturating(x), _successes, _failures, _requiredSuccesses));

	/// <inheritdoc />
	[Pure]
	public override TReal CumulativeDistribution(TInteger x)
		=> TReal.CreateSaturating(NegativeHypergeometricFunctions.CumulativeDistribution<double>(long.CreateSaturating(x), _successes, _failures, _requiredSuccesses));

	/// <inheritdoc />
	[Pure]
	public override TReal LogCumulativeDistribution(TInteger x)
		=> TReal.CreateSaturating(NegativeHypergeometricFunctions.LogCumulativeDistribution<double>(long.CreateSaturating(x), _successes, _failures, _requiredSuccesses));

	#endregion

	/// <inheritdoc />
	[Pure]
	public override TInteger Quantile(TReal p)
		=> TInteger.CreateChecked(NegativeHypergeometricFunctions.Quantile(double.CreateChecked(p), _successes, _failures, _requiredSuccesses));

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public TReal SurvivalFunction(TInteger x)
		=> TReal.CreateSaturating(NegativeHypergeometricFunctions.SurvivalFunction<double>(long.CreateSaturating(x), _successes, _failures, _requiredSuccesses));

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public TReal LogSurvivalFunction(TInteger x)
		=> TReal.CreateSaturating(NegativeHypergeometricFunctions.LogSurvivalFunction<double>(long.CreateSaturating(x), _successes, _failures, _requiredSuccesses));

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

		if (x == Maximum)
			return TReal.Zero;

		if (x == Minimum)
			return LogProbabilityMass(x);

		return DiscreteProbability.LogHazard(LogProbabilityMass(x), LogSurvivalFunction(x - TInteger.One));
	}

	#endregion

	#region Factorial Moments

	/// <summary>Calculates the falling factorial moment of the specified order.</summary>
	[Pure]
	public TReal FactorialMoment(int order) 
		=> TReal.CreateSaturating(NegativeHypergeometricFunctions.FactorialMoment<TReal>(order, _successes, _failures, _requiredSuccesses));

	/// <summary>Calculates the natural logarithm of the factorial moment.</summary>
	[Pure]
	public TReal LogFactorialMoment(int order)
		=> NegativeHypergeometricFunctions.LogFactorialMoment<TReal>(order, _successes, _failures, _requiredSuccesses);

	#endregion

	#region Generating Functions

	/// <summary>Evaluates the expectation of z raised to the random count.</summary>
	[Pure]
	public TReal ProbabilityGeneratingFunction(TReal z)
		=> TReal.CreateSaturating(NegativeHypergeometricFunctions.ProbabilityGeneratingFunction(_successes, _failures, _requiredSuccesses, double.CreateChecked(z)));

	/// <summary>Calculates the natural logarithm of the probability generating function.</summary>
	[Pure]
	public TReal LogProbabilityGeneratingFunction(TReal z)
		=> NegativeHypergeometricFunctions.LogProbabilityGeneratingFunction(_successes, _failures, _requiredSuccesses, z);

	#endregion

	#region Object Methods

	/// <inheritdoc />
	[Pure]
	public override string ToString() 
		=> $"Negative Hypergeometric Distribution [Successes = {Successes}, Failures = {Failures}, RequiredSuccesses = {RequiredSuccesses}]";

	/// <inheritdoc />
	[Pure]
	public override bool Equals(object? obj) => obj is NegativeHypergeometricDistribution<TInteger, TReal> other
	                                            && Successes == other.Successes
	                                            && Failures == other.Failures
	                                            && RequiredSuccesses == other.RequiredSuccesses;

	/// <inheritdoc />
	[Pure]
	public override int GetHashCode() 
		=> HashCode.Combine(Successes, Failures, RequiredSuccesses);

	#endregion
}
