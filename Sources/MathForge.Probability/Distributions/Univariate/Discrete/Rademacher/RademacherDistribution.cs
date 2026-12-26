using System.Numerics;
using MathForge.Characteristics.GeneratingFunctions;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.Rademacher;

/// <summary>
/// Represents a generalized Rademacher distribution.
/// </summary>
/// <typeparam name="TInteger">The signed integer numeric type.</typeparam>
/// <typeparam name="TReal">The floating-point numeric type.</typeparam>
[Categories("Distributions", "Univariate", "Discrete", "Finite")]
public sealed  partial class RademacherDistribution<TInteger, TReal> : DiscreteDistribution<TInteger, TReal>,
	IUnivariateMoments<TReal>,
	IRawMoments<TReal>,
	ICentralMoments<TReal>,
	IStandardizedMoments<TReal>,
	ICumulants<TReal>,
	IMultipleModes<TInteger>,
	IBoundedSupport<TInteger>,
	IDiscreteHazardFunction<TInteger, TReal>,
	ILogMomentGeneratingFunction<TReal>,
	ISupport<TInteger>
	where TInteger : IBinaryInteger<TInteger>, ISignedNumber<TInteger>
	where TReal : IFloatingPointIeee754<TReal>
{
	private readonly RademacherFunctions<TReal> _functions;
	
	/// <summary>Initializes a standard Rademacher distribution.</summary>
	public RademacherDistribution() : this(Fractions<TReal>.Half) { }

	/// <summary>
	/// Initializes a generalized Rademacher distribution.
	/// </summary>
	/// <param name="probability">The probability of a positive outcome.</param>
	public RademacherDistribution(TReal probability)
	{
		_functions = new RademacherFunctions<TReal>(probability);
	}
	
	/// <summary>Gets the standard symmetric Rademacher distribution.</summary>
	public static RademacherDistribution<TInteger, TReal> Symmetric { get; } = new(Fractions<TReal>.Half);

	/// <summary>Gets the probability of a positive outcome.</summary>
	public TReal Probability => _functions.P;

	/// <summary>Gets the probability of a positive outcome.</summary>
	public TReal P => _functions.P;

	/// <summary>Gets the probability of a negative outcome.</summary>
	public TReal Q => _functions.Q;
	
	#region Classification

	/// <summary>Indicates whether the distribution is symmetric.</summary>
	public bool IsSymmetric => _functions.IsSymmetric;

	/// <summary>Indicates whether the distribution is standard Rademacher.</summary>
	public bool IsStandard => _functions.IsStandard;

	/// <summary>Indicates whether the distribution is degenerate.</summary>
	public bool IsDegenerate => _functions.IsDegenerate;

	/// <summary>Indicates whether the distribution is uniform on its support.</summary>
	public bool IsUniform => _functions.IsUniform;

	#endregion

	#region Support

	/// <summary>Gets the lower support boundary.</summary>
	public TInteger Minimum => _functions.Minimum<TInteger>();

	/// <summary>Gets the upper support boundary.</summary>
	public TInteger Maximum => _functions.Maximum<TInteger>();

	/// <summary>Determines whether a value belongs to the support.</summary>
	[Pure]
	public bool Contains(TInteger value)
		=> _functions.Contains(value);

	#endregion

	#region Characteristics

	/// <summary>Gets the arithmetic mean.</summary>
	public TReal Mean => _functions.Mean;

	/// <summary>Gets the lower median of the distribution.</summary>
	public override TInteger Median => Quantile(Fractions<TReal>.Half);

	/// <summary>Gets the variance.</summary>
	public TReal Variance => _functions.Variance;

	/// <summary>Gets the standard deviation.</summary>
	public TReal StandardDeviation => _functions.StandardDeviation;

	/// <summary>Gets the skewness.</summary>
	public TReal Skewness => _functions.Skewness;

	/// <summary>Gets the kurtosis.</summary>
	public TReal Kurtosis => _functions.Kurtosis;

	/// <summary>Gets the excess kurtosis.</summary>
	public TReal ExcessKurtosis => _functions.ExcessKurtosis;

	/// <summary>Gets the Shannon entropy in nats.</summary>
	public TReal Entropy => _functions.Entropy;

	/// <summary>Gets the univariate moment characteristics.</summary>
	public UnivariateMoments<TReal> Moments => _functions.Moments;

	/// <summary>Gets the modes of the distribution.</summary>
	public IReadOnlyList<TInteger> Modes => NumericUtils.LessThan(P, Fractions<TReal>.Half)
			? Constants.NegativeModes
			: NumericUtils.GreaterThan(P, Fractions<TReal>.Half) ? Constants.PositiveModes : Constants.SymmetricModes;

	/// <summary>Gets the first quartile.</summary>
	public TInteger FirstQuartile => Quantile(Fractions<TReal>.Quarter);

	/// <summary>Gets the third quartile.</summary>
	public TInteger ThirdQuartile => Quantile(Fractions<TReal>.ThreeQuarters);

	/// <summary>Gets the interquartile range.</summary>
	public TInteger InterquartileRange => ThirdQuartile - FirstQuartile;

	#endregion

	/// <inheritdoc />
	public override TInteger Sample(IRandom random)
		=> RademacherSampler.Sample<TInteger, TReal>(random, P);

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

	/// <summary>Calculates the logarithmic cumulative distribution function.</summary>
	[Pure]
	public override TReal LogCumulativeDistribution(TInteger x)
		=> _functions.LogCumulativeDistribution(x);

	#endregion

	/// <inheritdoc />
	[Pure]
	public override TInteger Quantile(TReal p)
		=> _functions.Quantile<TInteger>(p);

	#region Reliability

	/// <summary>Calculates the survival function.</summary>
	[Pure]
	public TReal SurvivalFunction(TInteger x)
		=> _functions.SurvivalFunction(x);

	/// <summary>Calculates the logarithmic survival function.</summary>
	[Pure]
	public TReal LogSurvivalFunction(TInteger x)
		=> _functions.LogSurvivalFunction(x);

	/// <summary>Calculates the discrete hazard function.</summary>
	[Pure]
	public TReal HazardFunction(TInteger x)
		=> _functions.HazardFunction(x);

	/// <summary>Calculates the logarithmic discrete hazard function.</summary>
	[Pure]
	public TReal LogHazardFunction(TInteger x)
		=> _functions.LogHazardFunction(x);

	/// <summary>Calculates the cumulative hazard function.</summary>
	[Pure]
	public TReal CumulativeHazardFunction(TInteger x)
		=> _functions.CumulativeHazardFunction(x);

	/// <summary>Calculates the logarithmic cumulative hazard function.</summary>
	[Pure]
	public TReal LogCumulativeHazardFunction(TInteger x)
		=> _functions.LogCumulativeHazardFunction(x);

	#endregion

	#region Object Methods

	/// <inheritdoc />
	[Pure]
	public override string ToString()
		=> $"Rademacher Distribution [Probability = {Probability}]";

	/// <inheritdoc />
	[Pure]
	public override bool Equals(object? obj)
		=> obj is RademacherDistribution<TInteger, TReal> other && Probability.Equals(other.Probability);

	/// <inheritdoc />
	[Pure]
	public override int GetHashCode()
		=> HashCode.Combine(typeof(RademacherDistribution<TInteger, TReal>), Probability);

	#endregion

	private static class Constants
	{
		public static readonly IReadOnlyList<TInteger> NegativeModes = Array.AsReadOnly([TInteger.NegativeOne]);

		public static readonly IReadOnlyList<TInteger> PositiveModes = Array.AsReadOnly([TInteger.One]);

		public static readonly IReadOnlyList<TInteger> SymmetricModes = Array.AsReadOnly([TInteger.NegativeOne, TInteger.One]);
	}
}
