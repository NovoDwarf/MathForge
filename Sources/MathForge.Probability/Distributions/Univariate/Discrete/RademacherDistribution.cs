using System.Numerics;
using MathForge.Characteristics.GeneratingFunctions;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Quantiles;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Functions;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Logarithmic;
using MathForge.Random.Abstractions;
using MathForge.Sampling.Discrete;

namespace MathForge.Distributions.Univariate.Discrete;

/// <summary>
/// Represents a generalized Rademacher distribution.
/// </summary>
/// <typeparam name="TInteger">The signed integer numeric type.</typeparam>
/// <typeparam name="TReal">The floating-point numeric type.</typeparam>
[Categories("Distributions", "Univariate", "Discrete", "Finite")]
public sealed  class RademacherDistribution<TInteger, TReal> : DiscreteDistribution<TInteger, TReal>,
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

	/// <summary>Gets the standard symmetric Rademacher distribution.</summary>
	public static RademacherDistribution<TInteger, TReal> Symmetric { get; } = new(Fractions<TReal>.Half);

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

	#region Parameters

	/// <summary>Gets the probability of a positive outcome.</summary>
	public TReal Probability => _functions.P;

	/// <summary>Gets the probability of a positive outcome.</summary>
	public TReal P => _functions.P;

	/// <summary>Gets the probability of a negative outcome.</summary>
	public TReal Q => _functions.Q;

	#endregion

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

	#endregion

	#region Modality

	/// <summary>Gets the modes of the distribution.</summary>
	public IReadOnlyList<TInteger> Modes => P < Fractions<TReal>.Half
			? Constants.NegativeModes
			: P > Fractions<TReal>.Half ? Constants.PositiveModes : Constants.SymmetricModes;

	#endregion

	#region Quartiles

	/// <summary>Gets the first quartile.</summary>
	public TInteger FirstQuartile => Quantile(Fractions<TReal>.Quarter);

	/// <summary>Gets the third quartile.</summary>
	public TInteger ThirdQuartile => Quantile(Fractions<TReal>.ThreeQuarters);

	/// <summary>Gets the interquartile range.</summary>
	public TInteger InterquartileRange => ThirdQuartile - FirstQuartile;

	#endregion

	#region Sampling

	/// <inheritdoc />
	public override TInteger Sample(IRandom random)
		=> RademacherSampler.Sample<TInteger, TReal>(random, P);

	#endregion

	#region Probability Mass

	/// <inheritdoc />
	[Pure]
	public override TReal ProbabilityMass(TInteger x)
		=> _functions.ProbabilityMass(x);

	/// <inheritdoc />
	[Pure]
	public override TReal LogProbabilityMass(TInteger x)
		=> _functions.LogProbabilityMass(x);

	#endregion

	#region Cumulative Distribution

	/// <inheritdoc />
	[Pure]
	public override TReal CumulativeDistribution(TInteger x)
		=> _functions.CumulativeDistribution(x);

	/// <summary>Calculates the logarithmic cumulative distribution function.</summary>
	[Pure]
	public override TReal LogCumulativeDistribution(TInteger x)
		=> _functions.LogCumulativeDistribution(x);

	#endregion

	#region Quantiles

	/// <inheritdoc />
	[Pure]
	public override TInteger Quantile(TReal p)
		=> _functions.Quantile<TInteger>(p);

	#endregion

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

	#region Raw Moments

	/// <summary>Calculates a raw moment.</summary>
	[Pure]
	public TReal RawMoment(int order)
		=> _functions.RawMoment(order);

	/// <summary>Calculates a raw moment in signed logarithmic representation.</summary>
	[Pure]
	public SignedLog<TReal> SignedLogRawMoment(int order)
		=> _functions.LogRawMoment(order);

	/// <summary>Calculates the logarithm of the absolute raw moment.</summary>
	[Pure]
	public TReal LogAbsoluteRawMoment(int order)
		=> SignedLogRawMoment(order).LogMagnitude;

	#endregion

	#region Central Moments

	/// <summary>Calculates a central moment.</summary>
	[Pure]
	public TReal CentralMoment(int order)
		=> _functions.CentralMoment(order);

	/// <summary>Calculates a central moment in signed logarithmic representation.</summary>
	[Pure]
	public SignedLog<TReal> SignedLogCentralMoment(int order)
		=> _functions.LogCentralMoment(order);

	/// <summary>Calculates the logarithm of the absolute central moment.</summary>
	[Pure]
	public TReal LogAbsoluteCentralMoment(int order)
		=> SignedLogCentralMoment(order).LogMagnitude;

	#endregion

	#region Standardized Moments

	/// <summary>Calculates a standardized moment.</summary>
	[Pure]
	public TReal StandardizedMoment(int order)
		=> _functions.StandardizedMoment(order);

	/// <summary>
	/// Calculates a standardized moment in signed logarithmic representation.
	/// </summary>
	[Pure]
	public SignedLog<TReal> SignedLogStandardizedMoment(int order)
		=> _functions.LogStandardizedMoment(order);

	/// <summary>
	/// Calculates the logarithm of the absolute standardized moment.
	/// </summary>
	[Pure]
	public TReal LogAbsoluteStandardizedMoment(int order)
		=> SignedLogStandardizedMoment(order).LogMagnitude;

	#endregion

	#region Cumulants

	/// <summary>Calculates a cumulant.</summary>
	[Pure]
	public TReal Cumulant(int order)
		=> _functions.Cumulant(order);

	/// <summary>Calculates a cumulant in signed logarithmic representation.</summary>
	[Pure]
	public SignedLog<TReal> SignedLogCumulant(int order)
		=> _functions.LogCumulant(order);

	/// <summary>Calculates the logarithm of the absolute cumulant.</summary>
	[Pure]
	public TReal LogAbsoluteCumulant(int order)
		=> SignedLogCumulant(order).LogMagnitude;

	/// <summary>Calculates a cumulant of the standardized variable.</summary>
	[Pure]
	public TReal StandardizedCumulant(int order)
		=> _functions.StandardizedCumulant(order);

	#endregion

	#region Generating Functions

	/// <summary>Calculates the moment generating function.</summary>
	[Pure]
	public TReal MomentGeneratingFunction(TReal t)
		=> _functions.MomentGeneratingFunction(t);

	/// <summary>Calculates the logarithmic moment generating function.</summary>
	[Pure]
	public TReal LogMomentGeneratingFunction(TReal t)
		=> _functions.LogMomentGeneratingFunction(t);

	/// <summary>Calculates the cumulant generating function.</summary>
	[Pure]
	public TReal CumulantGeneratingFunction(TReal t)
		=> _functions.CumulantGeneratingFunction(t);

	/// <summary>Calculates the Laplace transform.</summary>
	[Pure]
	public TReal LaplaceTransform(TReal s)
		=> _functions.LaplaceTransform(s);

	/// <summary>Calculates the logarithmic Laplace transform.</summary>
	[Pure]
	public TReal LogLaplaceTransform(TReal s)
		=> _functions.LogLaplaceTransform(s);

	#endregion

	#region Equality

	/// <inheritdoc />
	public override string ToString()
		=> $"Rademacher Distribution [Probability = {Probability}]";

	/// <inheritdoc />
	public override bool Equals(object? obj)
		=> obj is RademacherDistribution<TInteger, TReal> other && Probability.Equals(other.Probability);

	/// <inheritdoc />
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