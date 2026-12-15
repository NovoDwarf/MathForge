using MathForge.Numerics.Exceptions;
using System.Numerics;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Intervals;
using MathForge.Numerics.Constants;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.Hypergeometric;

/// <summary>Represents the success count in a sample drawn without replacement.</summary>
/// <typeparam name="TInteger">The integer type representing outcomes.</typeparam>
/// <typeparam name="TReal">The floating-point type for probabilities and characteristics.</typeparam>
[Categories("Distributions", "Univariate", "Discrete", "Finite")]
public sealed class HypergeometricDistribution<TInteger, TReal> :
	DiscreteDistribution<TInteger, TReal>,
	IUnivariateMoments<TReal>,
	IMultipleModes<TInteger>,
	IDiscreteIntervalSupport<TInteger>,
	IDiscreteHazardFunction<TInteger, TReal>,
	IFactorialMoments<TReal>
	where TInteger : IBinaryInteger<TInteger>
	where TReal : IFloatingPointIeee754<TReal>
{
	private readonly long _populationSize;
	private readonly long _successStates;
	private readonly long _draws;
	private readonly long _minimum;
	private readonly long _maximum;
	
	private readonly UnivariateMoments<double> _moments;
	private readonly IReadOnlyList<TInteger> _modes;

	/// <summary>Initializes the default parameters.</summary>
	public HypergeometricDistribution() : this(TInteger.CreateChecked(20), TInteger.CreateChecked(5), TInteger.CreateChecked(10)) { }

	/// <summary>Initializes the success count in a sample drawn without replacement.</summary>
	public HypergeometricDistribution(TInteger populationSize, TInteger successStates, TInteger draws)
	{
		MathArgumentException.ThrowIfNegativeOrZero(populationSize);
		MathArgumentException.ThrowIfNegative(successStates);
		MathArgumentException.ThrowIfGreaterThan(successStates, populationSize);
		MathArgumentException.ThrowIfNegative(draws);
		MathArgumentException.ThrowIfGreaterThan(draws, populationSize);

		PopulationSize = populationSize;
		SuccessStates = successStates;
		Draws = draws;

		_populationSize = long.CreateChecked(populationSize);
		_successStates = long.CreateChecked(successStates);
		_draws = long.CreateChecked(draws);
		
		MathArgumentException.ThrowIfGreaterThan(_populationSize, Floats.DoubleMaxSafeInteger, nameof(populationSize), "Population exceeds the numerical backend limit.");

		_minimum = HypergeometricFunctions.Minimum(_populationSize, _successStates, _draws);
		_maximum = HypergeometricFunctions.Maximum(_populationSize, _successStates, _draws);

		Minimum = TInteger.CreateChecked(_minimum);
		Maximum = TInteger.CreateChecked(_maximum);

		_moments = HypergeometricFunctions.CalculateMoments<double>(_populationSize, _successStates, _draws);
		_modes = Array.AsReadOnly(Array.ConvertAll(HypergeometricFunctions.GetModes(_populationSize, _successStates, _draws), static k => TInteger.CreateChecked(k)));
	}

	/// <summary>The number of items in the population.</summary>
	public TInteger PopulationSize { get; }

	/// <summary>The number of success states in the population.</summary>
	public TInteger SuccessStates { get; }

	/// <summary>The number of draws without replacement.</summary>
	public TInteger Draws { get; }

	/// <summary>The number of failure states in the population.</summary>
	public TInteger FailureStates => PopulationSize - SuccessStates;

	/// <summary>The success probability.</summary>
	public TReal P => TReal.CreateSaturating((double)_successStates / _populationSize);

	/// <summary>The complementary probability.</summary>
	public TReal Q => TReal.CreateSaturating((double)(_populationSize - _successStates) / _populationSize);

	/// <summary>The fraction of the population drawn.</summary>
	public TReal SamplingFraction => TReal.CreateSaturating((double)_draws / _populationSize);
	
	/// <summary>Whether all probability is concentrated at one value.</summary>
	public bool IsDegenerate => Minimum == Maximum;

	#region Support

	/// <summary>The lower support bound.</summary>
	public TInteger Minimum { get; }

	/// <summary>The upper support bound.</summary>
	public TInteger Maximum { get; }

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
	public TReal StandardDeviation => TReal.CreateSaturating(Math.Sqrt(_moments.Variance));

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
			return Minimum;

		return TInteger.CreateChecked(HypergeometricSampler.Sample(random, _populationSize, _successStates, _draws));
	}

	#region Probability Functions

	/// <inheritdoc />
	[Pure]
	public override TReal ProbabilityMass(TInteger x)
	{
		if (x < Minimum || x > Maximum)
			return TReal.Zero;

		if (IsDegenerate)
			return TReal.One;

		return TReal.CreateSaturating(Math.Exp(HypergeometricFunctions.LogProbabilityMass<double>(long.CreateChecked(x), _populationSize, _successStates, _draws)));
	}

	/// <inheritdoc />
	[Pure]
	public override TReal LogProbabilityMass(TInteger x)
	{
		if (x < Minimum || x > Maximum)
			return TReal.NegativeInfinity;

		if (IsDegenerate)
			return TReal.Zero;

		return TReal.CreateSaturating(HypergeometricFunctions.LogProbabilityMass<double>(long.CreateChecked(x), _populationSize, _successStates, _draws));
	}

	/// <inheritdoc />
	[Pure]
	public override TReal CumulativeDistribution(TInteger x)
	{
		if (x < Minimum)
			return TReal.Zero;

		if (x >= Maximum)
			return TReal.One;

		return TReal.CreateSaturating(Math.Exp(HypergeometricFunctions.LogCumulativeDistribution<double>(long.CreateChecked(x), _populationSize, _successStates, _draws)));
	}

	/// <inheritdoc />
	[Pure]
	public override TReal LogCumulativeDistribution(TInteger x)
	{
		if (x < Minimum)
			return TReal.NegativeInfinity;

		if (x >= Maximum)
			return TReal.Zero;

		return TReal.CreateSaturating(HypergeometricFunctions.LogCumulativeDistribution<double>(long.CreateChecked(x), _populationSize, _successStates, _draws));
	}

	#endregion

	/// <inheritdoc />
	[Pure]
	public override TInteger Quantile(TReal p)
	{
		ValidateProbability(p);

		if (IsDegenerate || p == TReal.Zero)
			return Minimum;

		if (p == TReal.One)
			return Maximum;

		return TInteger.CreateChecked(HypergeometricFunctions.Quantile(double.CreateChecked(p), _populationSize, _successStates, _draws));
	}

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public TReal SurvivalFunction(TInteger x)
	{
		if (x < Minimum)
			return TReal.One;

		if (x >= Maximum)
			return TReal.Zero;

		return TReal.CreateSaturating(Math.Exp(HypergeometricFunctions.LogSurvivalFunction<double>(long.CreateChecked(x), _populationSize, _successStates, _draws)));
	}

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public TReal LogSurvivalFunction(TInteger x)
	{
		if (x < Minimum)
			return TReal.Zero;

		if (x >= Maximum)
			return TReal.NegativeInfinity;

		return TReal.CreateSaturating(HypergeometricFunctions.LogSurvivalFunction<double>(long.CreateChecked(x), _populationSize, _successStates, _draws));
	}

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
	{
		return TReal.CreateSaturating(HypergeometricFunctions.FactorialMoment<double>(order, _populationSize, _successStates, _draws));
	}

	/// <summary>Calculates the natural logarithm of the factorial moment.</summary>
	[Pure]
	public TReal LogFactorialMoment(int order)
		=> TReal.CreateSaturating(HypergeometricFunctions.LogFactorialMoment<double>(order, _populationSize, _successStates, _draws));

	#endregion

	#region Object Methods

	/// <inheritdoc />
	[Pure]
	public override string ToString() 
		=> $"Hypergeometric Distribution [Population = {PopulationSize}, Successes = {SuccessStates}, Draws = {Draws}]";

	/// <inheritdoc />
	[Pure]
	public override bool Equals(object? obj) => obj is HypergeometricDistribution<TInteger, TReal> other
	                                            && PopulationSize == other.PopulationSize
	                                            && SuccessStates == other.SuccessStates
	                                            && Draws == other.Draws;

	/// <inheritdoc />
	[Pure]
	public override int GetHashCode()
		=> HashCode.Combine(PopulationSize, SuccessStates, Draws);

	#endregion
}
