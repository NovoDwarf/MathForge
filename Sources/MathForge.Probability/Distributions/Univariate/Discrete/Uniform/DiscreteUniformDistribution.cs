using MathForge.Numerics.Exceptions;
using System.Numerics;
using MathForge.Characteristics.Entropy;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Modality.Sets;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Intervals;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.Uniform;

/// <summary>Represents a uniform law on consecutive integers.</summary>
/// <typeparam name="TInteger">The integer type representing outcomes.</typeparam>
/// <typeparam name="TReal">The floating-point type for probabilities and characteristics.</typeparam>
[Categories("Distributions", "Univariate", "Discrete", "Finite")]
public sealed class DiscreteUniformDistribution<TInteger, TReal> :
	DiscreteDistribution<TInteger, TReal>,
	IUnivariateMoments<TReal>,
	IDiscreteIntervalSupport<TInteger>,
	IModalDistribution<TInteger>,
	IDiscreteHazardFunction<TInteger, TReal>,
	IShannonEntropy<TReal>
	where TInteger : IBinaryInteger<TInteger>
	where TReal : IFloatingPointIeee754<TReal>
{
	private readonly DiscreteUniformFunctions<TInteger, TReal> _functions;
	
	/// <summary>Initializes the default parameters.</summary>
	public DiscreteUniformDistribution() : this(TInteger.Zero, TInteger.One) { }

	/// <summary>Initializes a uniform law on consecutive integers.</summary>
	public DiscreteUniformDistribution(TInteger minimum, TInteger maximum)
	{
		MathGuard.ThrowIfLessThan(maximum, minimum);

		Minimum = minimum;
		Maximum = maximum;

		_functions = new DiscreteUniformFunctions<TInteger, TReal>(minimum, maximum);

		Support = DiscreteInterval.Closed(minimum, maximum);

		Modes = new DiscreteIntervalModalSet<TInteger>(minimum, maximum);
	}
	
	/// <summary>Gets the number of equally likely integers, including both endpoints.</summary>
	public BigInteger Size => _functions.Size;

	/// <summary>Whether all probability is concentrated at one value.</summary>
	public bool IsDegenerate => _functions.IsDegenerate;

	#region Support

	/// <summary>The lower support bound.</summary>
	public TInteger Minimum { get; }

	/// <summary>The upper support bound.</summary>
	public TInteger Maximum { get; }

	/// <summary>Gets the difference between the largest and smallest supported integers.</summary>
	public BigInteger Range => _functions.Range;

	/// <summary>The interval of possible values.</summary>
	public DiscreteInterval<TInteger> Support { get; }

	/// <summary>Checks whether the value belongs to the support.</summary>
	[Pure]
	public bool Contains(TInteger value) => Support.Contains(value);

	#endregion

	#region Characteristics

	/// <summary>The locations of maximal probability mass.</summary>
	public IModalSet<TInteger> Modes { get; }

	/// <summary>The set of modes.</summary>
	public IModalSet<TInteger> ModalSet => Modes;

	/// <summary>The expected value.</summary>
	public TReal Mean => _functions.Mean;

	/// <inheritdoc />
	public override TInteger Median => _functions.Median;

	/// <summary>The second central moment.</summary>
	public TReal Variance => _functions.Variance;

	/// <summary>The square root of the variance.</summary>
	public TReal StandardDeviation => _functions.StandardDeviation;

	/// <summary>The third standardized moment.</summary>
	public TReal Skewness => _functions.Skewness;

	/// <summary>The fourth standardized moment minus three.</summary>
	public TReal ExcessKurtosis => _functions.ExcessKurtosis;

	/// <summary>The Shannon entropy.</summary>
	public TReal Entropy => _functions.Entropy;

	#endregion

	/// <inheritdoc />
	public override TInteger Sample(IRandom random)
		=> UniformIntegerSampler.Sample<TInteger>(random, _functions.LowerBound, Size);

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
		=> _functions.HazardFunction(x);

	#endregion

	#region Object Methods

	/// <inheritdoc />
	[Pure]
	public override string ToString() 
		=> $"Discrete Uniform Distribution [Minimum = {Minimum}, Maximum = {Maximum}]";

	/// <inheritdoc />
	[Pure]
	public override bool Equals(object? obj) 
		=> obj is DiscreteUniformDistribution<TInteger, TReal> other && Minimum == other.Minimum && Maximum == other.Maximum;

	/// <inheritdoc />
	[Pure]
	public override int GetHashCode() 
		=> HashCode.Combine(Minimum, Maximum);

	#endregion
}
