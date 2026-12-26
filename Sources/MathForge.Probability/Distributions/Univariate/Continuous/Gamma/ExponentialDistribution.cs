using System.Numerics;
using MathForge.Characteristics.Dispersion;
using MathForge.Characteristics.Entropy;
using MathForge.Characteristics.GeneratingFunctions;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Modality.Sets;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Quantiles;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Continuous.Gamma;

/// <summary>
/// Represents an exponential distribution with a positive rate parameter.
/// </summary>
/// <typeparam name="T">The floating-point type.</typeparam>
[Categories("Distributions", "Univariate", "Continuous", "Semibounded")]
[UsedImplicitly]
public sealed partial class ExponentialDistribution<T> : ContinuousDistribution<T>,
	IUnivariateMoments<T>,
	IRawMoments<T>,
	ICentralMoments<T>,
	IStandardizedMoments<T>,
	ICumulants<T>,
	ILowerBoundedSupport<T>,
	IMode<T>,
	IHazardFunction<T>,
	ILogMomentGeneratingFunction<T>,
	IDifferentialEntropy<T>,
	IQuartiles<T>,
	IMedianAbsoluteDeviation<T>
	where T : IFloatingPointIeee754<T>
{
	private readonly T _logRate;
	
	/// <summary>Initializes the default parameters.</summary>
	public ExponentialDistribution() : this(T.One) { }

	/// <summary>Initializes an exponential waiting time parameterized by rate.</summary>
	public ExponentialDistribution(T rate)
	{
		MathGuard.ThrowIfNotFinite(rate);
		MathGuard.ThrowIfNegativeOrZero(rate);

		Rate = rate;
		Scale = T.One / rate;

		_logRate = T.Log(rate);

		ModalSet = new SingletonModalSet<T>(T.Zero);
	}
	
	/// <summary>The rate parameter.</summary>
	public T Rate { get; }

	/// <summary>The scale parameter.</summary>
	public T Scale { get; }
	
	#region Classification

	/// <summary>
	/// Indicates whether the distribution has a unit rate.
	/// </summary>
	public bool IsStandard => NumericUtils.AreEqual(Rate, T.One);

	/// <summary>
	/// Indicates whether the distribution has the memoryless property.
	/// </summary>
	public bool IsMemoryless => true;

	#endregion

	#region Support

	/// <summary>The lower bound of the distribution support.</summary>
	public T Minimum => T.Zero;

	/// <summary>The upper bound of the distribution support.</summary>
	public T Maximum => T.PositiveInfinity;

	/// <inheritdoc />
	[Pure]
	public bool Contains(T value)
		=> T.IsFinite(value) && NumericUtils.GreaterThanOrEqual(value, Minimum);

	#endregion

	#region Characteristics

	/// <inheritdoc />
	public T Mean => Scale;

	/// <inheritdoc />
	public override T Median => Logs<T>.NaturalTwo / Rate;

	/// <inheritdoc />
	public T Mode => T.Zero;

	/// <inheritdoc />
	public T Variance => Scale * Scale;

	/// <inheritdoc />
	public T StandardDeviation => Scale;

	/// <inheritdoc />
	public T Skewness => Numbers<T>.Two;

	/// <inheritdoc />
	public T ExcessKurtosis => Numbers<T>.Six;

	/// <inheritdoc />
	public T Kurtosis => Numbers<T>.Nine;

	/// <inheritdoc />
	public T DifferentialEntropy => T.One - _logRate;

	/// <inheritdoc />
	public T FirstQuartile => -T.LogP1(-Fractions<T>.Quarter) / Rate;

	/// <inheritdoc />
	public T ThirdQuartile => Numbers<T>.Two * Logs<T>.NaturalTwo / Rate;

	/// <inheritdoc />
	public T InterquartileRange => Logs<T>.NaturalThree / Rate;

	/// <inheritdoc />
	public T MedianAbsoluteDeviation => Constants.MedianAbsoluteDeviation / Rate;

	/// <inheritdoc />
	public IModalSet<T> ModalSet { get; }

	/// <inheritdoc />
	public UnivariateMoments<T> Moments => new(Mean, Variance, Skewness, ExcessKurtosis);

	#endregion

	/// <inheritdoc />
	public override T Sample(IRandom random)
		=> ExponentialSampler.Sample(random, Rate);

	#region Probability Functions

	/// <inheritdoc />
	[Pure]
	public override T ProbabilityDensity(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThan(x, T.Zero) || T.IsPositiveInfinity(x))
			return T.Zero;

		if (T.IsZero(x))
			return Rate;

		return T.Exp(LogProbabilityDensity(x));
	}

	/// <inheritdoc />
	[Pure]
	public override T LogProbabilityDensity(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThan(x, T.Zero))
			return T.NegativeInfinity;

		return T.FusedMultiplyAdd(-Rate, x, _logRate);
	}

	/// <inheritdoc />
	[Pure]
	public override T CumulativeDistribution(T x)
		=> StandardExponentialFunctions.CumulativeDistribution(Standardize(x));

	/// <inheritdoc />
	[Pure]
	public override T LogCumulativeDistribution(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		if (NumericUtils.LessThanOrEqual(x, T.Zero))
			return T.NegativeInfinity;

		var z = Standardize(x);

		return T.IsZero(z) ? _logRate + T.Log(x) : StandardExponentialFunctions.LogCumulativeDistribution(z);
	}

	#endregion

	/// <inheritdoc />
	[Pure]
	public override T Quantile(T p)
		=> Destandardize(StandardExponentialFunctions.Quantile(p));

	#region Reliability

	/// <inheritdoc />
	[Pure]
	public T SurvivalFunction(T x)
		=> StandardExponentialFunctions.SurvivalFunction(Standardize(x));

	/// <inheritdoc />
	[Pure]
	public T LogSurvivalFunction(T x)
		=> StandardExponentialFunctions.LogSurvivalFunction(Standardize(x));

	/// <inheritdoc />
	[Pure]
	public T HazardFunction(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		return NumericUtils.LessThan(x, T.Zero) ? T.Zero : Rate;
	}

	/// <inheritdoc />
	[Pure]
	public T LogHazardFunction(T x)
	{
		if (T.IsNaN(x))
			return T.NaN;

		return NumericUtils.LessThan(x, T.Zero) ? T.NegativeInfinity : _logRate;
	}

	/// <inheritdoc />
	[Pure]
	public T CumulativeHazardFunction(T x)
		=> -LogSurvivalFunction(x);

	#endregion

	#region Transformations

	/// <summary>
	/// Transforms a value to the standard exponential distribution.
	/// </summary>
	[Pure]
	public T Standardize(T x)
		=> Rate * x;

	/// <summary>
	/// Transforms a standard exponential value to this distribution.
	/// </summary>
	[Pure]
	public T Destandardize(T x)
		=> x / Rate;

	#endregion

	#region Object Methods

	/// <inheritdoc />
	[Pure]
	public override string ToString()
		=> $"Exponential Distribution [Rate = {Rate}]";

	/// <inheritdoc />
	[Pure]
	public override bool Equals(object? obj)
		=> obj is ExponentialDistribution<T> other && Rate.Equals(other.Rate);

	/// <inheritdoc />
	[Pure]
	public override int GetHashCode()
		=> HashCode.Combine(typeof(ExponentialDistribution<T>), Rate);

	#endregion

	private static class Constants
	{
		/// <summary>
		/// The median absolute deviation of the standard
		/// exponential distribution.
		/// </summary>
		public static readonly T MedianAbsoluteDeviation = T.Asinh(Fractions<T>.Half);
	}
}
