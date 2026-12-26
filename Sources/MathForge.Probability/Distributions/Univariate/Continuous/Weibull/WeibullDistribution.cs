using System.Numerics;
using MathForge.Characteristics.Entropy;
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
using MathForge.Numerics.Logarithmic;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Continuous.Weibull;

/// <summary>Represents the Weibull distribution parameterized by shape and scale.</summary>
/// <typeparam name="T">The floating-point type used in calculations.</typeparam>
[Categories("Distributions", "Univariate", "Continuous", "Semibounded")]
public sealed class WeibullDistribution<T> :
	ContinuousDistribution<T>,
	IUnivariateMoments<T>,
	IRawMoments<T>,
	ICentralMoments<T>,
	IStandardizedMoments<T>,
	IIntervalSupport<T>,
	IModalDistribution<T>,
	IHazardFunction<T>,
	IDifferentialEntropy<T>,
	ICumulants<T>
	where T : IFloatingPointIeee754<T>
{
	private static readonly T Half = Fractions<T>.Half;
	private static readonly Interval<T> SupportInterval = Interval.ClosedOpen(T.Zero, T.PositiveInfinity);
	private readonly WeibullFunctions<T> _functions;

	/// <summary>Initializes the default parameters.</summary>
	public WeibullDistribution() : this(T.One, T.One) { }

	/// <summary>Initializes the Weibull distribution parameterized by shape and scale.</summary>
	public WeibullDistribution(T shape, T scale)
	{
		MathGuard.ThrowIfNotFinite(shape);
		MathGuard.ThrowIfNegativeOrZero(shape);

		MathGuard.ThrowIfNotFinite(scale);
		MathGuard.ThrowIfNegativeOrZero(scale);

		Shape = shape;
		Scale = scale;

		_functions = new WeibullFunctions<T>(shape, scale);

		Moments = _functions.Moments;
		ModalSet = new SingletonModalSet<T>(_functions.Mode);
	}

	/// <summary>The shape parameter.</summary>
	public T Shape { get; }

	/// <summary>The scale parameter.</summary>
	public T Scale { get; }

	#region Classification

	/// <summary>Whether the law reduces to one exponential waiting time.</summary>
	public bool IsExponential => NumericUtils.AreEqual(Shape, T.One);

	/// <summary>Whether the parameters give the standard form of the law.</summary>
	public bool IsStandard => NumericUtils.AreEqual(Shape, T.One) && NumericUtils.AreEqual(Scale, T.One);

	/// <summary>Whether the shape gives a Rayleigh distribution.</summary>
	public bool IsRayleigh => NumericUtils.AreEqual(Shape, Numbers<T>.Two);

	#endregion

	#region Support

	/// <summary>The lower support bound.</summary>
	public T Minimum => T.Zero;

	/// <summary>The upper support bound.</summary>
	public T Maximum => T.PositiveInfinity;

	/// <summary>The interval of possible values.</summary>
	public Interval<T> Support => SupportInterval;

	/// <summary>Checks whether the value belongs to the support.</summary>
	[Pure]
	public bool Contains(T value) => Support.Contains(value);

	#endregion

	#region Characteristics

	/// <summary>The expected value.</summary>
	public T Mean => Moments.Mean;

	/// <inheritdoc />
	public override T Median => _functions.Median;

	/// <summary>A point at which the density or mass is maximal.</summary>
	public T Mode => _functions.Mode;

	/// <summary>The second central moment.</summary>
	public T Variance => Moments.Variance;

	/// <summary>The square root of the variance.</summary>
	public T StandardDeviation => _functions.StandardDeviation;

	/// <summary>The third standardized moment.</summary>
	public T Skewness => Moments.Skewness;

	/// <summary>The fourth standardized moment minus three.</summary>
	public T ExcessKurtosis => Moments.ExcessKurtosis;

	/// <summary>The fourth standardized moment.</summary>
	public T Kurtosis => Moments.Kurtosis;

	/// <summary>The differential entropy.</summary>
	public T DifferentialEntropy => _functions.DifferentialEntropy;

	/// <summary>The mean, variance, skewness and excess kurtosis.</summary>
	public UnivariateMoments<T> Moments { get; }

	/// <summary>The set of modes.</summary>
	public IModalSet<T> ModalSet { get; }

	#endregion

	/// <inheritdoc />
	public override T Sample(IRandom random)
	{
		MathGuard.ThrowIfNull(random);
		return WeibullSampler<T>.Sample(random, Shape, Scale);
	}

	#region Probability Functions

	/// <inheritdoc />
	[Pure]
	public override T ProbabilityDensity(T x)
		=> _functions.ProbabilityDensity(x);

	/// <inheritdoc />
	[Pure]
	public override T LogProbabilityDensity(T x)
		=> _functions.LogProbabilityDensity(x);

	/// <inheritdoc />
	[Pure]
	public override T CumulativeDistribution(T x)
		=> _functions.CumulativeDistribution(x);

	/// <inheritdoc />
	[Pure]
	public override T LogCumulativeDistribution(T x)
		=> _functions.LogCumulativeDistribution(x);

	#endregion

	/// <inheritdoc />
	[Pure]
	public override T Quantile(T p)
	{
		ValidateProbability(p);

		if (NumericUtils.AreEqual(p, T.Zero))
			return Minimum;

		if (NumericUtils.AreEqual(p, T.One))
			return Maximum;

		if (NumericUtils.AreEqual(p, Half))
			return Median;

		return _functions.Quantile(p);
	}

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public T SurvivalFunction(T x)
		=> _functions.SurvivalFunction(x);

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public T LogSurvivalFunction(T x)
		=> _functions.LogSurvivalFunction(x);

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public T HazardFunction(T x)
		=> _functions.HazardFunction(x);

	/// <summary>Calculates the natural logarithm of the hazard function.</summary>
	[Pure]
	public T LogHazardFunction(T x)
		=> _functions.LogHazardFunction(x);

	/// <summary>Calculates the negative logarithm of the survival probability.</summary>
	[Pure]
	public T CumulativeHazardFunction(T x)
		=> _functions.CumulativeHazardFunction(x);

	/// <summary>Calculates the natural logarithm of the cumulative hazard function.</summary>
	[Pure]
	public T LogCumulativeHazardFunction(T x)
		=> _functions.LogCumulativeHazardFunction(x);

	#endregion

	#region Raw Moments

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public T RawMoment(int order)
		=> _functions.RawMoment(order);

	/// <summary>Calculates the natural logarithm of the raw moment.</summary>
	[Pure]
	public T LogRawMoment(int order)
		=> _functions.LogRawMoment(order);

	#endregion

	#region Central Moments

	/// <summary>Calculates the moment about the mean of the specified order.</summary>
	[Pure]
	public T CentralMoment(int order)
		=> _functions.CentralMoment(order);

	/// <summary>Returns the sign and logarithmic magnitude of the central moment.</summary>
	[Pure]
	public SignedLog<T> SignedLogCentralMoment(int order)
		=> _functions.LogCentralMoment(order);

	#endregion

	#region Standardized Moments

	/// <summary>Calculates the moment of the centered and standardized variable.</summary>
	[Pure]
	public T StandardizedMoment(int order)
		=> _functions.StandardizedMoment(order);

	/// <summary>Returns the sign and logarithmic magnitude of the standardized moment.</summary>
	[Pure]
	public SignedLog<T> SignedLogStandardizedMoment(int order)
		=> _functions.LogStandardizedMoment(order);

	#endregion

	#region Cumulants

	/// <summary>Calculates the cumulant of the specified order.</summary>
	[Pure]
	public T Cumulant(int order)
		=> _functions.Cumulant(order);

	/// <summary>Returns the sign and logarithmic magnitude of the cumulant.</summary>
	[Pure]
	public SignedLog<T> SignedLogCumulant(int order)
		=> _functions.LogCumulant(order);

	/// <summary>Calculates the cumulant after standardization.</summary>
	[Pure]
	public T StandardizedCumulant(int order)
		=> _functions.StandardizedCumulant(order);

	#endregion

	#region Object Methods

	/// <inheritdoc />
	[Pure]
	public override string ToString()
		=> $"Weibull Distribution [Shape = {Shape}, Scale = {Scale}]";

	/// <inheritdoc />
	[Pure]
	public override bool Equals(object? obj)
		=> obj is WeibullDistribution<T> other && Shape.Equals(other.Shape) && Scale.Equals(other.Scale);

	/// <inheritdoc />
	[Pure]
	public override int GetHashCode()
		=> HashCode.Combine(typeof(WeibullDistribution<T>), Shape, Scale);

	#endregion
}
