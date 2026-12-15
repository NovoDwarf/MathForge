using System.Numerics;
using MathForge.Characteristics.Dispersion;
using MathForge.Characteristics.Entropy;
using MathForge.Characteristics.GeneratingFunctions;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Modality.Sets;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Quantiles;
using MathForge.Characteristics.Reliability;
using MathForge.Core.Attributes;
using MathForge.Functions.Normal;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;
using MathForge.Random.Abstractions;
using MathForge.Sampling.Continuous;

namespace MathForge.Distributions.Univariate.Continuous.Normal;

/// <summary>
/// Represents a continuous normal distribution.
/// </summary>
/// <typeparam name="T">The floating-point numeric type.</typeparam>
[Categories("Distributions", "Univariate", "Continuous", "Unbounded")]
public sealed partial class NormalDistribution<T>
	: ContinuousDistribution<T>,
	  IUnivariateMoments<T>,
	  IRawMoments<T>,
	  ICentralMoments<T>,
	  IStandardizedMoments<T>,
	  ICumulants<T>,
	  IMode<T>,
	  IHazardFunction<T>,
	  ILogMomentGeneratingFunction<T>,
	  IDifferentialEntropy<T>,
	  IQuartiles<T>,
	  IMedianAbsoluteDeviation<T>
	where T : IFloatingPointIeee754<T>
{
	private readonly T _logStandardDeviation;

	/// <summary>
	/// Initializes a standard normal distribution.
	/// </summary>
	public NormalDistribution() : this(T.Zero, T.One) { }

	/// <summary>
	/// Initializes a normal distribution with the specified parameters.
	/// </summary>
	public NormalDistribution(T mean, T standardDeviation)
	{
		MathArgumentException.ThrowIfNotFinite(mean);

		MathArgumentException.ThrowIfNotFinite(standardDeviation);
		MathArgumentException.ThrowIfNegativeOrZero(standardDeviation);

		Mean = mean;
		StandardDeviation = standardDeviation;

		_logStandardDeviation = T.Log(standardDeviation);

		ModalSet = new SingletonModalSet<T>(mean);
	}

	#region Parameters

	/// <summary>Gets the mean of the distribution.</summary>
	public T Mean { get; }

	/// <summary>Gets the standard deviation.</summary>
	public T StandardDeviation { get; }

	/// <summary>Indicates whether the distribution is standard normal.</summary>
	public bool IsStandard
		=> T.IsZero(Mean) && StandardDeviation == T.One;

	/// <summary>Indicates whether the distribution is symmetric.</summary>
	public bool IsSymmetric => true;

	#endregion

	#region Characteristics

	/// <summary>Gets the lower support boundary.</summary>
	public T Minimum => T.NegativeInfinity;

	/// <summary>Gets the upper support boundary.</summary>
	public T Maximum => T.PositiveInfinity;

	/// <summary>Gets the median.</summary>
	public override T Median => Mean;

	/// <summary>Gets the mode.</summary>
	public T Mode => Mean;

	/// <summary>Gets the variance.</summary>
	public T Variance => StandardDeviation * StandardDeviation;

	/// <summary>Gets the skewness.</summary>
	public T Skewness => T.Zero;

	/// <summary>Gets the kurtosis.</summary>
	public T Kurtosis => Numbers<T>.Three;

	/// <summary>Gets the excess kurtosis.</summary>
	public T ExcessKurtosis => T.Zero;

	/// <summary>Gets the differential entropy.</summary>
	public T DifferentialEntropy => NormalConstants<T>.DifferentialEntropy + _logStandardDeviation;

	/// <summary>Gets the first quartile.</summary>
	public T FirstQuartile => Destandardize(-NormalConstants<T>.UpperQuartile);

	/// <summary>Gets the third quartile.</summary>
	public T ThirdQuartile => Destandardize(NormalConstants<T>.UpperQuartile);

	/// <summary>Gets the interquartile range.</summary>
	public T InterquartileRange => NormalConstants<T>.InterquartileRange * StandardDeviation;

	/// <summary>Gets the median absolute deviation.</summary>
	public T MedianAbsoluteDeviation => NormalConstants<T>.MedianAbsoluteDeviation * StandardDeviation;

	/// <summary>Gets the modal set.</summary>
	public IModalSet<T> ModalSet { get; }

	/// <summary>Gets the univariate moment characteristics.</summary>
	public UnivariateMoments<T> Moments => new(Mean, Variance, Skewness, ExcessKurtosis);

	/// <summary>Determines whether a value belongs to the support.</summary>
	[Pure]
	public bool Contains(T value)
		=> T.IsFinite(value);

	#endregion

	#region Sampling

	/// <inheritdoc />
	public override T Sample(IRandom random)
		=> NormalSampler.Sample(random, Mean, StandardDeviation);

	#endregion

	#region Probability Density

	/// <inheritdoc />
	[Pure]
	public override T ProbabilityDensity(T x)
		=> T.Exp(LogProbabilityDensity(x));

	/// <inheritdoc />
	[Pure]
	public override T LogProbabilityDensity(T x)
		=> StandardNormalFunctions.LogProbabilityDensity(Standardize(x)) - _logStandardDeviation;

	#endregion

	#region Cumulative Distribution

	/// <inheritdoc />
	[Pure]
	public override T CumulativeDistribution(T x)
		=> StandardNormalFunctions.CumulativeDistribution(Standardize(x));

	/// <summary>
	/// Calculates the logarithmic cumulative distribution function.
	/// </summary>
	[Pure]
	public override T LogCumulativeDistribution(T x)
		=> StandardNormalFunctions.LogCumulativeDistribution(Standardize(x));

	#endregion

	#region Quantiles

	/// <inheritdoc />
	[Pure]
	public override T Quantile(T p)
		=> Destandardize(StandardNormalFunctions.Quantile(p));

	#endregion

	#region Reliability

	/// <summary>Calculates the survival function.</summary>
	[Pure]
	public T SurvivalFunction(T x)
		=> StandardNormalFunctions.SurvivalFunction(Standardize(x));

	/// <summary>Calculates the logarithmic survival function.</summary>
	[Pure]
	public T LogSurvivalFunction(T x)
		=> StandardNormalFunctions.LogSurvivalFunction(Standardize(x));

	/// <summary>Calculates the hazard rate.</summary>
	[Pure]
	public T HazardFunction(T x)
		=> T.Exp(LogHazardFunction(x));

	/// <summary>Calculates the logarithmic hazard rate.</summary>
	[Pure]
	public T LogHazardFunction(T x)
		=> StandardNormalFunctions.LogHazardFunction(Standardize(x)) - _logStandardDeviation;

	/// <summary>Calculates the cumulative hazard function.</summary>
	[Pure]
	public T CumulativeHazardFunction(T x)
		=> -LogSurvivalFunction(x);

	/// <summary>
	/// Calculates the logarithmic cumulative hazard function.
	/// </summary>
	[Pure]
	public T LogCumulativeHazardFunction(T x)
		=> T.Log(CumulativeHazardFunction(x));

	#endregion

	#region Raw Moments

	/// <summary>Calculates a raw moment.</summary>
	[Pure]
	public T RawMoment(int order)
		=> NormalMomentFunctions.RawMoment(Mean, StandardDeviation, order);

	/// <summary>
	/// Calculates a raw moment in signed logarithmic representation.
	/// </summary>
	[Pure]
	public SignedLog<T> SignedLogRawMoment(int order)
		=> NormalMomentFunctions.SignedLogRawMoment(Mean, StandardDeviation, order);

	/// <summary>
	/// Calculates the logarithm of the absolute raw moment.
	/// </summary>
	[Pure]
	public T LogAbsoluteRawMoment(int order)
		=> NormalMomentFunctions.LogAbsoluteRawMoment(Mean, StandardDeviation, order);

	#endregion

	#region Central Moments

	/// <summary>Calculates a central moment.</summary>
	[Pure]
	public T CentralMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);

		return order switch
		{
			0 => T.One,
			2 => Variance,
			_ => (order & 1) != 0 ? T.Zero : T.Exp(LogCentralMoment(order))
		};
	}

	/// <summary>Calculates a logarithmic central moment.</summary>
	[Pure]
	public T LogCentralMoment(int order)
	{
		MathArgumentException.ThrowIfNegative(order);
		return MomentMath.ScaleLogMoment(StandardNormalFunctions.LogCentralMoment<T>(order), _logStandardDeviation, order);
	}

	#endregion

	#region Standardized Moments

	/// <summary>Calculates a standardized moment.</summary>
	[Pure]
	public T StandardizedMoment(int order)
		=> StandardNormalFunctions.StandardizedMoment<T>(order);

	/// <summary>Calculates a logarithmic standardized moment.</summary>
	[Pure]
	public T LogStandardizedMoment(int order)
		=> StandardNormalFunctions.LogCentralMoment<T>(order);

	#endregion

	#region Cumulants

	/// <summary>Calculates a cumulant.</summary>
	[Pure]
	public T Cumulant(int order)
	{
		MathArgumentException.ThrowIfNegativeOrZero(order);

		return order switch
		{
			1 => Mean,
			2 => Variance,
			_ => T.Zero
		};
	}

	/// <summary>
	/// Calculates a cumulant in signed logarithmic representation.
	/// </summary>
	[Pure]
	public SignedLog<T> SignedLogCumulant(int order)
	{
		MathArgumentException.ThrowIfNegativeOrZero(order);

		return order switch
		{
			1 => SignedLog<T>.FromValue(Mean),
			2 => new SignedLog<T>(T.One, Numbers<T>.Two * _logStandardDeviation),
			_ => SignedLog<T>.Zero
		};
	}

	/// <summary>Calculates a cumulant of the standardized variable.</summary>
	[Pure]
	public T StandardizedCumulant(int order)
		=> StandardNormalFunctions.Cumulant<T>(order);

	#endregion

	#region Generating Functions

	/// <summary>Calculates the moment generating function.</summary>
	[Pure]
	public T MomentGeneratingFunction(T t)
		=> T.Exp(LogMomentGeneratingFunction(t));

	/// <summary>
	/// Calculates the logarithmic moment generating function.
	/// </summary>
	[Pure]
	public T LogMomentGeneratingFunction(T t)
		=> NormalMomentFunctions.LogMomentGeneratingFunction(Mean, StandardDeviation, t);

	/// <summary>Calculates the cumulant generating function.</summary>
	[Pure]
	public T CumulantGeneratingFunction(T t)
		=> LogMomentGeneratingFunction(t);

	#endregion

	#region Transformations

	/// <summary>
	/// Transforms a value into a standard normal variate.
	/// </summary>
	[Pure]
	public T Standardize(T x)
	{
		var difference = x - Mean;

		if (T.IsInfinity(difference) && T.IsFinite(x))
			return x / StandardDeviation - Mean / StandardDeviation;
		
		return difference / StandardDeviation;
	}

	/// <summary>
	/// Transforms a standard normal variate into a normal variate.
	/// </summary>
	[Pure]
	public T Destandardize(T z)
		=> T.FusedMultiplyAdd(StandardDeviation, z, Mean);

	#endregion

	#region Equality

	/// <inheritdoc />
	public override string ToString()
		=> $"Normal Distribution [Mean = {Mean}, StdDev = {StandardDeviation}]";

	/// <inheritdoc />
	public override bool Equals(object? obj)
		=> obj is NormalDistribution<T> other && Mean.Equals(other.Mean) && StandardDeviation.Equals(other.StandardDeviation);

	/// <inheritdoc />
	public override int GetHashCode()
		=> HashCode.Combine(typeof(NormalDistribution<T>), Mean, StandardDeviation);

	#endregion
}