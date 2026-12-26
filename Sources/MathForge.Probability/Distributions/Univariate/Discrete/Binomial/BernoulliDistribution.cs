using System.Numerics;
using MathForge.Characteristics.Entropy;
using MathForge.Characteristics.GeneratingFunctions;
using MathForge.Characteristics.Modality.Sets;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Intervals;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.Binomial;

/// <summary>Represents the outcome of one trial encoded as zero or one.</summary>
/// <typeparam name="TInteger">The integer type representing outcomes.</typeparam>
/// <typeparam name="TReal">The floating-point type for probabilities and characteristics.</typeparam>
[Categories("Distributions", "Univariate", "Discrete", "Finite")]
public sealed partial class BernoulliDistribution<TInteger, TReal> :
	DiscreteDistribution<TInteger, TReal>,
	IUnivariateMoments<TReal>,
	IRawMoments<TReal>,
	ICentralMoments<TReal>,
	IStandardizedMoments<TReal>,
	IFactorialMoments<TReal>,
	IDiscreteIntervalSupport<TInteger>,
	IModalDistribution<TInteger>,
	IDiscreteHazardFunction<TInteger, TReal>,
	IShannonEntropy<TReal>,
	ILogMomentGeneratingFunction<TReal>,
	IProbabilityGeneratingFunction<TReal>,
	ICumulants<TReal>
	where TInteger : IBinaryInteger<TInteger>
	where TReal : IFloatingPointIeee754<TReal>
{
	private static readonly TReal Half = Fractions<TReal>.Half;

	private static readonly IModalSet<TInteger> ZeroModalSet = new SingletonModalSet<TInteger>(TInteger.Zero);
	private static readonly IModalSet<TInteger> OneModalSet = new SingletonModalSet<TInteger>(TInteger.One);
	private static readonly IModalSet<TInteger> BothModalSet = new FiniteModalSet<TInteger>([TInteger.Zero, TInteger.One]);

	private readonly BernoulliFunctions<TReal> _functions;

	/// <summary>Initializes the default parameters.</summary>
	public BernoulliDistribution() : this(Half) { }

	/// <summary>Initializes the outcome of one trial encoded as zero or one.</summary>
	public BernoulliDistribution(TReal probability)
	{
		MathGuard.ThrowIfNotFinite(probability);
		MathGuard.ThrowIfNotInRange(probability, Interval.Normalized<TReal>());

		Probability = probability;

		_functions = new BernoulliFunctions<TReal>(probability);

		Support = DiscreteInterval.Closed(Minimum, Maximum);
		ModalSet = CalculateModalSet();
	}

	/// <summary>The probability parameter.</summary>
	public TReal Probability { get; }

	/// <summary>The success probability.</summary>
	public TReal P => Probability;

	/// <summary>The complementary probability.</summary>
	public TReal Q => _functions.Q;

	#region Classification

	/// <summary>Whether all probability is concentrated at one value.</summary>
	public bool IsDegenerate => _functions.IsDegenerate;

	/// <summary>Whether the distribution is symmetric.</summary>
	public bool IsSymmetric => _functions.IsSymmetric;

	#endregion

	#region Support

	/// <summary>The lower support bound.</summary>
	public TInteger Minimum => NumericUtils.AreEqual(P, TReal.One) ? TInteger.One : TInteger.Zero;

	/// <summary>The upper support bound.</summary>
	public TInteger Maximum => NumericUtils.AreEqual(P, TReal.Zero) ? TInteger.Zero : TInteger.One;

	/// <summary>The interval of possible values.</summary>
	public DiscreteInterval<TInteger> Support { get; }

	/// <summary>Checks whether the value belongs to the support.</summary>
	[Pure]
	public bool Contains(TInteger value) => Support.Contains(value);

	#endregion

	#region Characteristics

	/// <summary>The expected value.</summary>
	public TReal Mean => P;

	/// <inheritdoc />
	public override TInteger Median => NumericUtils.GreaterThan(P, Half) ? TInteger.One : TInteger.Zero;

	/// <summary>The second central moment.</summary>
	public TReal Variance => _functions.Moments.Variance;

	/// <summary>The square root of the variance.</summary>
	public TReal StandardDeviation => _functions.StandardDeviation;

	/// <summary>The third standardized moment.</summary>
	public TReal Skewness => _functions.Moments.Skewness;

	/// <summary>The fourth standardized moment minus three.</summary>
	public TReal ExcessKurtosis => _functions.Moments.ExcessKurtosis;

	/// <summary>The fourth standardized moment.</summary>
	public TReal Kurtosis => _functions.Moments.Kurtosis;

	/// <summary>The Shannon entropy.</summary>
	public TReal Entropy => _functions.ShannonEntropy;

	/// <summary>The mean, variance, skewness and excess kurtosis.</summary>
	public UnivariateMoments<TReal> Moments => _functions.Moments;

	/// <summary>The set of modes.</summary>
	public IModalSet<TInteger> ModalSet { get; }

	#endregion

	#region Sampling

	/// <inheritdoc />
	public override TInteger Sample(IRandom random)
	{
		MathGuard.ThrowIfNull(random);

		return IsDegenerate
			? Minimum 
			: BernoulliSampler<TReal>.Sample<TInteger>(random, P);
	}

	/// <summary>Draws a Boolean outcome for one trial.</summary>
	public bool SampleBoolean(IRandom random)
	{
		MathGuard.ThrowIfNull(random);

		return IsDegenerate 
			? NumericUtils.AreEqual(P, TReal.One)
			: BernoulliSampler<TReal>.Sample(random, P);
	}

	#endregion

	#region Raw Moments

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public TReal RawMoment(int order)
		=> _functions.RawMoment(order);

	/// <summary>Calculates the natural logarithm of the raw moment.</summary>
	[Pure]
	public TReal LogRawMoment(int order)
		=> _functions.LogRawMoment(order);

	#endregion

	/// <summary>Calculates the moment about the mean of the specified order.</summary>
	[Pure]
	public TReal CentralMoment(int order)
		=> _functions.CentralMoment(order);

	/// <summary>Calculates the moment of the centered and standardized variable.</summary>
	[Pure]
	public TReal StandardizedMoment(int order)
		=> _functions.StandardizedMoment(order);

	#region Factorial Moments

	/// <summary>Calculates the falling factorial moment of the specified order.</summary>
	[Pure]
	public TReal FactorialMoment(int order)
		=> _functions.FactorialMoment(order);

	/// <summary>Calculates the natural logarithm of the factorial moment.</summary>
	[Pure]
	public TReal LogFactorialMoment(int order)
		=> _functions.LogFactorialMoment(order);

	#endregion

	/// <summary>Calculates the cumulant of the specified order.</summary>
	[Pure]
	public TReal Cumulant(int order)
		=> _functions.Cumulant(order);

	#region Generating Functions

	/// <summary>Evaluates the expectation of exp(tX).</summary>
	[Pure]
	public TReal MomentGeneratingFunction(TReal t)
		=> _functions.MomentGeneratingFunction(t);

	/// <summary>Calculates the natural logarithm of the moment generating function.</summary>
	[Pure]
	public TReal LogMomentGeneratingFunction(TReal t)
		=> _functions.LogMomentGeneratingFunction(t);

	/// <summary>Evaluates the expectation of z raised to the random count.</summary>
	[Pure]
	public TReal ProbabilityGeneratingFunction(TReal z)
		=> _functions.ProbabilityGeneratingFunction(z);

	/// <summary>Evaluates the logarithm of the moment generating function.</summary>
	[Pure]
	public TReal CumulantGeneratingFunction(TReal t)
		=> _functions.CumulantGeneratingFunction(t);

	/// <summary>Calculates the natural logarithm of the probability generating function.</summary>
	[Pure]
	public TReal LogProbabilityGeneratingFunction(TReal z)
		=> _functions.LogProbabilityGeneratingFunction(z);

	#endregion

	private IModalSet<TInteger> CalculateModalSet()
	{
		if (NumericUtils.LessThan(P, Half))
			return ZeroModalSet;

		if (NumericUtils.GreaterThan(P, Half))
			return OneModalSet;

		return BothModalSet;
	}

	#region Object Methods

	/// <inheritdoc />
	[Pure]
	public override string ToString()
		=> $"Bernoulli Distribution [Probability = {Probability}]";

	/// <inheritdoc />
	[Pure]
	public override bool Equals(object? obj)
		=> obj is BernoulliDistribution<TInteger, TReal> other && Probability.Equals(other.Probability);

	/// <inheritdoc />
	[Pure]
	public override int GetHashCode()
		=> HashCode.Combine(typeof(BernoulliDistribution<TInteger, TReal>), Probability);

	#endregion
}
