using System.Numerics;
using MathForge.Characteristics.GeneratingFunctions;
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

/// <summary>Represents the success count in independent trials with a common success probability.</summary>
/// <typeparam name="TInteger">The integer type representing outcomes.</typeparam>
/// <typeparam name="TReal">The floating-point type for probabilities and characteristics.</typeparam>
[Categories("Distributions", "Univariate", "Discrete", "Finite")]
public sealed class BinomialDistribution<TInteger, TReal> :
	DiscreteDistribution<TInteger, TReal>,
	IUnivariateMoments<TReal>,
	IRawMoments<TReal>,
	ICentralMoments<TReal>,
	IStandardizedMoments<TReal>,
	ILogMomentGeneratingFunction<TReal>,
	IMultipleModes<TInteger>,
	IDiscreteIntervalSupport<TInteger>,
	IDiscreteHazardFunction<TInteger, TReal>,
	IProbabilityGeneratingFunction<TReal>,
	ICumulants<TReal>,
	IFactorialMoments<TReal>
	where TInteger : IBinaryInteger<TInteger>
	where TReal : IFloatingPointIeee754<TReal>
{
	private readonly int _n;
	private readonly TReal _p;

	private readonly UnivariateMoments<TReal> _moments;

	/// <summary>Initializes the default parameters.</summary>
	public BinomialDistribution() : this(TInteger.CreateChecked(10), Fractions<TReal>.Half) { }

	/// <summary>Initializes the success count in independent trials with a common success probability.</summary>
	public BinomialDistribution(TInteger trials, TReal probability)
	{
		MathGuard.ThrowIfLessThan(trials, TInteger.Zero);

		MathGuard.ThrowIfNotProbability(probability);

		Trials = trials;
		Probability = probability;

		_n = int.CreateChecked(trials);
		_p = probability;
		_moments = BinomialFunctions.CalculateMoments(_n, _p);

		Modes = Array.AsReadOnly(Array.ConvertAll(BinomialFunctions.GetModes(_n, _p), static x => TInteger.CreateChecked(x)));
	}

	/// <summary>The number of independent trials.</summary>
	public TInteger Trials { get; }

	/// <summary>The probability parameter.</summary>
	public TReal Probability { get; }

	/// <summary>The success probability.</summary>
	public TReal P => Probability;

	/// <summary>The complementary probability.</summary>
	public TReal Q => TReal.One - P;

	#region Classification

	/// <summary>Whether all probability is concentrated at one value.</summary>
	public bool IsDegenerate => Trials == TInteger.Zero || NumericUtils.AreEqual(P, TReal.Zero) || NumericUtils.AreEqual(P, TReal.One);

	/// <summary>Whether the distribution is symmetric.</summary>
	public bool IsSymmetric => IsDegenerate || NumericUtils.AreEqual(P, Fractions<TReal>.Half);

	#endregion

	#region Support

	/// <summary>The lower support bound.</summary>
	public TInteger Minimum => NumericUtils.AreEqual(P, TReal.One) ? Trials : TInteger.Zero;

	/// <summary>The upper support bound.</summary>
	public TInteger Maximum => NumericUtils.AreEqual(P, TReal.Zero) ? TInteger.Zero : Trials;

	/// <summary>The interval of possible values.</summary>
	public DiscreteInterval<TInteger> Support => DiscreteInterval.Closed(Minimum, Maximum);

	/// <summary>Checks whether the value belongs to the support.</summary>
	[Pure]
	public bool Contains(TInteger value) => value >= Minimum && value <= Maximum;

	#endregion

	#region Characteristics

	/// <summary>The expected value.</summary>
	public TReal Mean => _moments.Mean;

	/// <summary>The second central moment.</summary>
	public TReal Variance => _moments.Variance;

	/// <summary>The square root of the variance.</summary>
	public TReal StandardDeviation => _moments.StandardDeviation;

	/// <summary>The third standardized moment.</summary>
	public TReal Skewness => _moments.Skewness;

	/// <summary>The fourth standardized moment minus three.</summary>
	public TReal ExcessKurtosis => _moments.ExcessKurtosis;

	/// <summary>The locations of maximal probability mass.</summary>
	public IReadOnlyList<TInteger> Modes { get; }

	#endregion

	/// <inheritdoc />
	public override TInteger Sample(IRandom random)
		=> TInteger.CreateChecked(BinomialSampler<TReal>.Sample(random, _n, _p));

	#region Probability Functions

	/// <inheritdoc />
	[Pure]
	public override TReal ProbabilityMass(TInteger x)
	{
		if (x < Minimum || x > Maximum)
			return TReal.Zero;

		return BinomialFunctions.ProbabilityMass(_n, int.CreateChecked(x), _p);
	}

	/// <inheritdoc />
	[Pure]
	public override TReal LogProbabilityMass(TInteger x)
	{
		if (x < Minimum || x > Maximum)
			return TReal.NegativeInfinity;

		return BinomialFunctions.LogProbabilityMass(_n, int.CreateChecked(x), _p);
	}

	/// <inheritdoc />
	[Pure]
	public override TReal CumulativeDistribution(TInteger x)
	{
		if (x < Minimum)
			return TReal.Zero;

		if (x >= Maximum)
			return TReal.One;

		return BinomialFunctions.CumulativeDistribution(_n, int.CreateChecked(x), _p);
	}

	/// <inheritdoc />
	[Pure]
	public override TReal LogCumulativeDistribution(TInteger x)
	{
		if (x < Minimum)
			return TReal.NegativeInfinity;

		if (x >= Maximum)
			return TReal.Zero;

		return BinomialFunctions.LogCumulativeDistribution(_n, int.CreateChecked(x), _p);
	}

	#endregion

	/// <inheritdoc />
	[Pure]
	public override TInteger Quantile(TReal p)
	{
		ValidateProbability(p);
		return TInteger.CreateChecked(BinomialFunctions.Quantile(_n, _p, p));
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

		return BinomialFunctions.SurvivalFunction(_n, int.CreateChecked(x), _p);
	}

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public TReal LogSurvivalFunction(TInteger x)
	{
		if (x < Minimum)
			return TReal.Zero;

		if (x >= Maximum)
			return TReal.NegativeInfinity;

		return BinomialFunctions.LogSurvivalFunction(_n, int.CreateChecked(x), _p);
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

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public TReal RawMoment(int order)
		=> BinomialFunctions.RawMoment(_n, _p, order);

	/// <summary>Calculates the moment about the mean of the specified order.</summary>
	[Pure]
	public TReal CentralMoment(int order)
		=> BinomialFunctions.CentralMoment(_n, _p, order);

	/// <summary>Calculates the moment of the centered and standardized variable.</summary>
	[Pure]
	public TReal StandardizedMoment(int order)
		=> BinomialFunctions.StandardizedMoment(_n, _p, order);

	#region Factorial Moments

	/// <summary>Calculates the falling factorial moment of the specified order.</summary>
	[Pure]
	public TReal FactorialMoment(int order)
		=> BinomialFunctions.FactorialMoment(_n, _p, order);

	/// <summary>Calculates the natural logarithm of the factorial moment.</summary>
	[Pure]
	public TReal LogFactorialMoment(int order)
		=> BinomialFunctions.LogFactorialMoment(_n, _p, order);

	#endregion

	/// <summary>Calculates the cumulant of the specified order.</summary>
	[Pure]
	public TReal Cumulant(int order)
		=> BinomialFunctions.Cumulant(_n, _p, order);

	#region Generating Functions

	/// <summary>Evaluates the expectation of z raised to the random count.</summary>
	[Pure]
	public TReal ProbabilityGeneratingFunction(TReal z)
		=> BinomialFunctions.ProbabilityGeneratingFunction(_n, _p, z);

	/// <summary>Calculates the natural logarithm of the probability generating function.</summary>
	[Pure]
	public TReal LogProbabilityGeneratingFunction(TReal z)
		=> BinomialFunctions.LogProbabilityGeneratingFunction(_n, _p, z);

	/// <summary>Evaluates the expectation of exp(tX).</summary>
	[Pure]
	public TReal MomentGeneratingFunction(TReal t)
		=> BinomialFunctions.MomentGeneratingFunction(_n, _p, t);

	/// <summary>Calculates the natural logarithm of the moment generating function.</summary>
	[Pure]
	public TReal LogMomentGeneratingFunction(TReal t)
		=> BinomialFunctions.LogMomentGeneratingFunction(_n, _p, t);

	/// <summary>Evaluates the logarithm of the moment generating function.</summary>
	[Pure]
	public TReal CumulantGeneratingFunction(TReal t)
		=> BinomialFunctions.CumulantGeneratingFunction(_n, _p, t);

	#endregion

	#region Object Methods

	/// <inheritdoc />
	[Pure]
	public override string ToString()
		=> $"Binomial Distribution [Trials = {Trials}, Probability = {Probability}]";

	/// <inheritdoc />
	[Pure]
	public override bool Equals(object? obj)
		=> obj is BinomialDistribution<TInteger, TReal> other && Trials.Equals(other.Trials) && Probability.Equals(other.Probability);

	/// <inheritdoc />
	[Pure]
	public override int GetHashCode()
		=> HashCode.Combine(typeof(BinomialDistribution<TInteger, TReal>), Trials, Probability);

	#endregion
}
