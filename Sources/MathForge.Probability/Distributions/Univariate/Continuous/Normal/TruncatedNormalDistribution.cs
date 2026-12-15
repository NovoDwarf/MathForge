using System.Numerics;
using MathForge.Characteristics.Entropy;
using MathForge.Characteristics.GeneratingFunctions;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Modality.Sets;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Intervals;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Sampling;

namespace MathForge.Distributions.Univariate.Continuous.Normal;

/// <summary>Represents a normal variable conditioned to lie between two bounds.</summary>
/// <typeparam name="T">The floating-point type used in calculations.</typeparam>
[Categories("Distributions", "Univariate", "Continuous", "Truncated")]
public sealed class TruncatedNormalDistribution<T> :
	ContinuousDistribution<T>,
	IUnivariateMoments<T>,
	IRawMoments<T>,
	ICentralMoments<T>,
	IStandardizedMoments<T>,
	IIntervalSupport<T>,
	IModalDistribution<T>,
	IHazardFunction<T>,
	IDifferentialEntropy<T>,
	ILogMomentGeneratingFunction<T>,
	ICumulants<T>
	where T : IFloatingPointIeee754<T>
{
	private static readonly T Half = Fractions<T>.Half;
	
	private readonly TruncatedNormalFunctions _functions;
	
	/// <summary>Initializes the default parameters.</summary>
	public TruncatedNormalDistribution() : this(T.Zero, T.One, T.Zero, T.One) { }

	/// <summary>Initializes a normal variable conditioned to lie between two bounds.</summary>
	public TruncatedNormalDistribution(T location, T scale, T minimum, T maximum)
	{
		MathArgumentException.ThrowIfNotFinite(location);

		MathArgumentException.ThrowIfNotFinite(scale);
		MathArgumentException.ThrowIfNegativeOrZero(scale);

		MathArgumentException.ThrowIfIsNaN(minimum);
		MathArgumentException.ThrowIfIsNaN(maximum);
		MathArgumentException.ThrowIfLessThanOrEqual(maximum, minimum);

		Location = location;
		Scale = scale;

		Minimum = minimum;
		Maximum = maximum;

		_functions = new TruncatedNormalFunctions(
			double.CreateChecked(location),
			double.CreateChecked(scale),
			double.CreateChecked(minimum),
			double.CreateChecked(maximum));

		Moments = _functions.Moments.ConvertTo<T>();

		Support = CreateSupport();
		ModalSet = new SingletonModalSet<T>(Mode);
	}

	/// <summary>The location parameter.</summary>
	public T Location { get; }

	/// <summary>The scale parameter.</summary>
	public T Scale { get; }

	/// <summary>The first shape parameter.</summary>
	public T Alpha => T.CreateSaturating(_functions.Alpha);

	/// <summary>The second shape parameter.</summary>
	public T Beta => T.CreateSaturating(_functions.Beta);

	/// <summary>The natural logarithm of the normalizing factor.</summary>
	public T LogNormalization => T.CreateSaturating(_functions.LogNormalization);
	
	#region Classification

	/// <summary>Whether the lower bound is finite.</summary>
	public bool IsLowerBounded => T.IsFinite(Minimum);

	/// <summary>Whether the upper bound is finite.</summary>
	public bool IsUpperBounded => T.IsFinite(Maximum);

	/// <summary>Whether the support has finite bounds.</summary>
	public bool IsBounded => IsLowerBounded && IsUpperBounded;

	/// <summary>Whether neither tail is truncated.</summary>
	public bool IsUntruncated => !IsLowerBounded && !IsUpperBounded;

	/// <summary>Whether the parameters give the standard form of the law.</summary>
	public bool IsStandard => Location == T.Zero && Scale == T.One;

	/// <summary>Whether the distribution is symmetric.</summary>
	public bool IsSymmetric => _functions.IsSymmetric;

	#endregion

	#region Support

	/// <summary>The lower support bound.</summary>
	public T Minimum { get; }

	/// <summary>The upper support bound.</summary>
	public T Maximum { get; }

	/// <summary>The interval of possible values.</summary>
	public Interval<T> Support { get; }

	/// <summary>Checks whether the value belongs to the support.</summary>
	[Pure]
	public bool Contains(T value) => Support.Contains(value);

	#endregion

	#region Characteristics

	/// <summary>The normalizing factor.</summary>
	public T Normalization => T.CreateSaturating(_functions.Normalization);

	/// <summary>The expected value.</summary>
	public T Mean => Moments.Mean;

	/// <inheritdoc />
	public override T Median => IsSymmetric ? Location : Quantile(Half);

	/// <summary>A point at which the density or mass is maximal.</summary>
	public T Mode => T.Clamp(Location, Minimum, Maximum);

	/// <summary>The second central moment.</summary>
	public T Variance => Moments.Variance;

	/// <summary>The square root of the variance.</summary>
	public T StandardDeviation => T.CreateSaturating(_functions.StandardDeviation);

	/// <summary>The third standardized moment.</summary>
	public T Skewness => Moments.Skewness;

	/// <summary>The fourth standardized moment minus three.</summary>
	public T ExcessKurtosis => Moments.ExcessKurtosis;

	/// <summary>The fourth standardized moment.</summary>
	public T Kurtosis => Moments.Kurtosis;

	/// <summary>The differential entropy.</summary>
	public T DifferentialEntropy => T.CreateSaturating(_functions.DifferentialEntropy);

	/// <summary>The mean, variance, skewness and excess kurtosis.</summary>
	public UnivariateMoments<T> Moments { get; }

	/// <summary>The set of modes.</summary>
	public IModalSet<T> ModalSet { get; }

	#endregion

	/// <inheritdoc />
	public override T Sample(IRandom random)
	{
		ArgumentNullException.ThrowIfNull(random);

		var p = UniformSampler.NextOpenUnit(random);

		return T.CreateSaturating(_functions.Quantile(p));
	}

	#region Probability Functions

	/// <inheritdoc />
	[Pure]
	public override T ProbabilityDensity(T x) 
		=> T.CreateSaturating(_functions.ProbabilityDensity(double.CreateChecked(x)));

	/// <inheritdoc />
	[Pure]
	public override T LogProbabilityDensity(T x) 
		=> T.CreateSaturating(_functions.LogProbabilityDensity(double.CreateChecked(x)));

	/// <inheritdoc />
	[Pure]
	public override T CumulativeDistribution(T x) 
		=> T.CreateSaturating(_functions.CumulativeDistribution(double.CreateChecked(x)));

	/// <inheritdoc />
	[Pure]
	public override T LogCumulativeDistribution(T x) 
		=> T.CreateSaturating(_functions.LogCumulativeDistribution(double.CreateChecked(x)));

	#endregion

	/// <inheritdoc />
	[Pure]
	public override T Quantile(T p)
	{
		ValidateProbability(p);

		if (p == T.Zero)
			return Minimum;

		if (p == T.One)
			return Maximum;

		if (IsSymmetric && p == Half)
			return Location;

		return T.CreateSaturating(_functions.Quantile(double.CreateChecked(p)));
	}

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public T SurvivalFunction(T x)
		=> T.CreateSaturating(_functions.SurvivalFunction(double.CreateChecked(x)));

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public T LogSurvivalFunction(T x) 
		=> T.CreateSaturating(_functions.LogSurvivalFunction(double.CreateChecked(x)));

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public T HazardFunction(T x) 
		=> T.CreateSaturating(_functions.HazardFunction(double.CreateChecked(x)));

	/// <summary>Calculates the natural logarithm of the hazard function.</summary>
	[Pure]
	public T LogHazardFunction(T x)
		=> T.CreateSaturating(_functions.LogHazardFunction(double.CreateChecked(x)));

	/// <summary>Calculates the negative logarithm of the survival probability.</summary>
	[Pure]
	public T CumulativeHazardFunction(T x) 
		=> -LogSurvivalFunction(x);

	#endregion

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public T RawMoment(int order)
		=> T.CreateSaturating(_functions.RawMoment(order));

	/// <summary>Calculates the moment about the mean of the specified order.</summary>
	[Pure]
	public T CentralMoment(int order)
		=> T.CreateSaturating(_functions.CentralMoment(order));

	/// <summary>Calculates the moment of the centered and standardized variable.</summary>
	[Pure]
	public T StandardizedMoment(int order)
		=> T.CreateSaturating(_functions.StandardizedMoment(order));

	/// <summary>Calculates the cumulant of the specified order.</summary>
	[Pure]
	public T Cumulant(int order)
		=> T.CreateSaturating(_functions.Cumulant(order));

	#region Generating Functions

	/// <summary>Evaluates the expectation of exp(tX).</summary>
	[Pure]
	public T MomentGeneratingFunction(T t)
		=> T.CreateSaturating(_functions.MomentGeneratingFunction(double.CreateChecked(t)));

	/// <summary>Calculates the natural logarithm of the moment generating function.</summary>
	[Pure]
	public T LogMomentGeneratingFunction(T t) 
		=> T.CreateSaturating(_functions.LogMomentGeneratingFunction(double.CreateChecked(t)));

	#endregion

	#region Transformations

	/// <summary>Maps a value to standard coordinates.</summary>
	[Pure]
	public T Standardize(T x) 
		=> T.CreateSaturating(_functions.Standardize(double.CreateChecked(x)));

	/// <summary>Maps a standardized value back to the original coordinates.</summary>
	[Pure]
	public T Destandardize(T z) 
		=> T.CreateSaturating(_functions.Destandardize(double.CreateChecked(z)));

	#endregion

	private Interval<T> CreateSupport()
	{
		if (IsBounded)
			return Interval.Closed(Minimum, Maximum);

		if (IsLowerBounded)
			return Interval.ClosedOpen(Minimum, Maximum);

		if (IsUpperBounded)
			return Interval.OpenClosed(Minimum, Maximum);

		return Interval.Open(Minimum, Maximum);
	}

	#region Object Methods

	/// <inheritdoc />
	[Pure]
	public override string ToString()
		=> $"Truncated Normal Distribution [Location = {Location}, Scale = {Scale}, Min = {Minimum}, Max = {Maximum}]";

	/// <inheritdoc />
	[Pure]
	public override bool Equals(object? obj) => obj is TruncatedNormalDistribution<T> other
	                                            && Location.Equals(other.Location)
	                                            && Scale.Equals(other.Scale)
	                                            && Minimum.Equals(other.Minimum)
	                                            && Maximum.Equals(other.Maximum);

	/// <inheritdoc />
	[Pure]
	public override int GetHashCode() 
		=> HashCode.Combine(typeof(TruncatedNormalDistribution<T>), Location, Scale, Minimum, Maximum);

	#endregion
}
