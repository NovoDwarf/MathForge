using System.Numerics;
using MathForge.Characteristics.GeneratingFunctions;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Intervals;
using MathForge.Numerical.Stability;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.Binomial;

/// <summary>
/// Represents a beta-binomial distribution.
/// </summary>
/// <typeparam name="TInteger">The discrete numeric type.</typeparam>
/// <typeparam name="TReal">The floating-point numeric type.</typeparam>
[Categories("Distributions", "Univariate", "Discrete", "Finite")]
public sealed partial class BetaBinomialDistribution<TInteger, TReal> : DiscreteDistribution<TInteger, TReal>,
	IUnivariateMoments<TReal>,
	IRawMoments<TReal>,
	ICentralMoments<TReal>,
	IStandardizedMoments<TReal>,
	ICumulants<TReal>,
	IFactorialMoments<TReal>,
	IMultipleModes<TInteger>,
	IDiscreteIntervalSupport<TInteger>,
	IProbabilityGeneratingFunction<TReal>,
	IDiscreteHazardFunction<TInteger, TReal>
	where TInteger : IBinaryInteger<TInteger>
	where TReal : IFloatingPointIeee754<TReal>
{
	private readonly int _trialCount;
	private readonly Lazy<IReadOnlyList<TInteger>> _modes;
    
	/// <summary>
	/// Initializes a beta-binomial distribution with default parameters.
	/// </summary>
	public BetaBinomialDistribution() : this(Numbers<TInteger>.Ten, TReal.One, TReal.One) { }

	/// <summary>
	/// Initializes a beta-binomial distribution.
	/// </summary>
	public BetaBinomialDistribution(TInteger trials, TReal alpha, TReal beta)
	{
		MathArgumentException.ThrowIfNegative(trials);

		MathArgumentException.ThrowIfNotFinite(alpha);
		MathArgumentException.ThrowIfNegativeOrZero(alpha);

		MathArgumentException.ThrowIfNotFinite(beta);
		MathArgumentException.ThrowIfNegativeOrZero(beta);

		_trialCount = int.CreateChecked(trials);

		Trials = trials;
		Alpha = alpha;
		Beta = beta;

		Moments = BetaBinomialFunctions.CalculateMoments(_trialCount, Alpha, Beta);
		MeanProbability = RatioMath.FractionOfSum(alpha, beta);

		var complementaryProbability = RatioMath.FractionOfSum(beta, alpha);

		ProbabilityVariance = MeanProbability * complementaryProbability * RatioMath.ReciprocalSum(alpha, beta, TReal.One);

		_modes = new Lazy<IReadOnlyList<TInteger>>(CalculateModes);
	}
    
	/// <summary>Gets the number of trials.</summary>
	public TInteger Trials { get; }

	/// <summary>Gets the first beta shape parameter.</summary>
	public TReal Alpha { get; }

	/// <summary>Gets the second beta shape parameter.</summary>
	public TReal Beta { get; }

	/// <summary>Gets the mean of the underlying success probability.</summary>
	public TReal MeanProbability { get; }

	/// <summary>Gets the variance of the underlying success probability.</summary>
	public TReal ProbabilityVariance { get; }
        
	#region Classification

	/// <summary>Indicates whether the distribution is degenerate.</summary>
	public bool IsDegenerate => TInteger.IsZero(Trials);

	/// <summary>Indicates whether the distribution is symmetric.</summary>
	public bool IsSymmetric => IsDegenerate || Alpha == Beta;

	/// <summary>Indicates whether the distribution is uniform.</summary>
	public bool IsUniform => IsDegenerate || (Alpha == TReal.One && Beta == TReal.One) || (Trials == TInteger.One && IsSymmetric);

	/// <summary>Indicates whether the distribution is Bernoulli.</summary>
	public bool IsBernoulli => Trials == TInteger.One;

	#endregion

	#region Support

	/// <summary>Gets the lower support boundary.</summary>
	public TInteger Minimum => TInteger.Zero;

	/// <summary>Gets the upper support boundary.</summary>
	public TInteger Maximum => Trials;

	/// <summary>Gets the discrete support interval.</summary>
	public DiscreteInterval<TInteger> Support
		=> DiscreteInterval.Closed(Minimum, Maximum);

	/// <summary>Determines whether a value belongs to the support.</summary>
	[Pure]
	public bool Contains(TInteger value)
		=> value >= Minimum && value <= Maximum;

	#endregion

	#region Characteristics

	/// <summary>Gets the arithmetic mean.</summary>
	public TReal Mean => Moments.Mean;

	/// <summary>Gets the median.</summary>
	public override TInteger Median
		=> Quantile(Fractions<TReal>.Half);

	/// <summary>Gets the variance.</summary>
	public TReal Variance => Moments.Variance;

	/// <summary>Gets the standard deviation.</summary>
	public TReal StandardDeviation => Moments.StandardDeviation;

	/// <summary>Gets the skewness.</summary>
	public TReal Skewness => Moments.Skewness;

	/// <summary>Gets the kurtosis.</summary>
	public TReal Kurtosis => Moments.Kurtosis;

	/// <summary>Gets the excess kurtosis.</summary>
	public TReal ExcessKurtosis => Moments.ExcessKurtosis;

	/// <summary>Gets the univariate moment characteristics.</summary>
	public UnivariateMoments<TReal> Moments { get; }

	/// <summary>Gets the modes of the distribution.</summary>
	public IReadOnlyList<TInteger> Modes => _modes.Value;

	#endregion

	/// <inheritdoc />
	public override TInteger Sample(IRandom random)
		=> TInteger.CreateChecked(BetaBinomialSampler.Sample(random, _trialCount, double.CreateChecked(Alpha), double.CreateChecked(Beta)));

	private IReadOnlyList<TInteger> CalculateModes()
	{
		var modes = BetaBinomialFunctions.GetModes(_trialCount, Alpha, Beta);

		return Array.AsReadOnly(Array.ConvertAll(modes, static x => TInteger.CreateChecked(x)));
	}

	#region Object Methods

	/// <inheritdoc />
	[Pure]
	public override string ToString()
		=> $"Beta-Binomial Distribution [Trials = {Trials}, Alpha = {Alpha}, Beta = {Beta}]";

	/// <inheritdoc />
	[Pure]
	public override bool Equals(object? obj)
		=> obj is BetaBinomialDistribution<TInteger, TReal> other
		   && Trials.Equals(other.Trials)
		   && Alpha.Equals(other.Alpha)
		   && Beta.Equals(other.Beta);

	/// <inheritdoc />
	[Pure]
	public override int GetHashCode()
		=> HashCode.Combine(typeof(BetaBinomialDistribution<TInteger, TReal>), Trials, Alpha, Beta);

	#endregion
}
