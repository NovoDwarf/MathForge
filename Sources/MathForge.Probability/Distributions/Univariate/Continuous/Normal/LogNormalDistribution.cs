using System.Numerics;
using MathForge.Characteristics.Entropy;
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

namespace MathForge.Distributions.Univariate.Continuous.Normal;

/// <summary>Represents a positive variable whose natural logarithm is normally distributed.</summary>
/// <typeparam name="T">The floating-point type used in calculations.</typeparam>
[Categories("Distributions", "Univariate", "Continuous", "Semibounded")]
public sealed class LogNormalDistribution<T> : ContinuousDistribution<T>,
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
	private readonly LogNormalFunctions<T> _functions;
	
	/// <summary>Initializes the default parameters.</summary>
	public LogNormalDistribution() : this(T.Zero, T.One) { }

	/// <summary>Initializes a positive variable whose natural logarithm is normally distributed.</summary>
	public LogNormalDistribution(T location, T scale)
	{
		MathArgumentException.ThrowIfNotFinite(location);

		MathArgumentException.ThrowIfNotFinite(scale);
		MathArgumentException.ThrowIfNegativeOrZero(scale);

		Location = location;
		Scale = scale;

		_functions = new LogNormalFunctions<T>(location, scale);

		Moments = _functions.Moments.ConvertTo<T>();
		ModalSet = new SingletonModalSet<T>(T.CreateSaturating(_functions.Mode));
	}
	
	/// <summary>The location parameter.</summary>
	public T Location { get; }

	/// <summary>The scale parameter.</summary>
	public T Scale { get; }
	
	/// <summary>Whether the parameters give the standard form of the law.</summary>
	public bool IsStandard => Location == T.Zero && Scale == T.One;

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
	public override T Median => T.CreateSaturating(_functions.Median);

	/// <summary>A point at which the density or mass is maximal.</summary>
	public T Mode => T.CreateSaturating(_functions.Mode);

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

	/// <summary>The geometric mean.</summary>
	public T GeometricMean => Median;

	/// <summary>The geometric standard deviation.</summary>
	public T GeometricStandardDeviation => T.CreateSaturating(_functions.GeometricStandardDeviation);

	/// <summary>The harmonic mean.</summary>
	public T HarmonicMean => T.CreateSaturating(_functions.HarmonicMean);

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
		return LogNormalSampler.Sample(random, Location, Scale);
	}

	#region Probability Functions

	/// <inheritdoc />
	[Pure]
	public override T ProbabilityDensity(T x)
		=> T.CreateSaturating(_functions.ProbabilityDensity(x));

	/// <inheritdoc />
	[Pure]
	public override T LogProbabilityDensity(T x)
		=> T.CreateSaturating(_functions.LogProbabilityDensity(x));

	/// <inheritdoc />
	[Pure]
	public override T CumulativeDistribution(T x)
		=> T.CreateSaturating(_functions.CumulativeDistribution(x));

	/// <inheritdoc />
	[Pure]
	public override T LogCumulativeDistribution(T x)
		=> T.CreateSaturating(_functions.LogCumulativeDistribution(x));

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

		return p == Half ? Median : T.CreateSaturating(_functions.Quantile(p));
	}

	#region Reliability

	/// <summary>Calculates P(X &gt; x).</summary>
	[Pure]
	public T SurvivalFunction(T x)
		=> T.CreateSaturating(_functions.SurvivalFunction(x));

	/// <summary>Calculates the natural logarithm of the survival function.</summary>
	[Pure]
	public T LogSurvivalFunction(T x)
		=> T.CreateSaturating(_functions.LogSurvivalFunction(x));

	/// <summary>Evaluates the hazard at the specified value.</summary>
	[Pure]
	public T HazardFunction(T x)
		=> T.CreateSaturating(_functions.HazardFunction(x));

	/// <summary>Calculates the natural logarithm of the hazard function.</summary>
	[Pure]
	public T LogHazardFunction(T x)
		=> T.CreateSaturating(_functions.LogHazardFunction(x));

	/// <summary>Calculates the negative logarithm of the survival probability.</summary>
	[Pure]
	public T CumulativeHazardFunction(T x)
		=> -LogSurvivalFunction(x);

	#endregion

	#region Raw Moments

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public T RawMoment(int order)
		=> T.CreateSaturating(_functions.RawMoment(order));

	/// <summary>Calculates the natural logarithm of the raw moment.</summary>
	[Pure]
	public T LogRawMoment(int order)
		=> _functions.LogRawMoment(order);

	#endregion

	#region Central Moments

	/// <summary>Calculates the moment about the mean of the specified order.</summary>
	[Pure]
	public T CentralMoment(int order)
		=> T.CreateSaturating(_functions.CentralMoment(order));

	/// <summary>Calculates the natural logarithm of the central moment.</summary>
	[Pure]
	public T LogCentralMoment(int order)
		=> _functions.LogCentralMoment(order);

	#endregion

	#region Standardized Moments

	/// <summary>Calculates the moment of the centered and standardized variable.</summary>
	[Pure]
	public T StandardizedMoment(int order)
		=> T.CreateSaturating(_functions.StandardizedMoment(order));

	/// <summary>Calculates the natural logarithm of the standardized moment.</summary>
	[Pure]
	public T LogStandardizedMoment(int order)
		=> _functions.LogStandardizedMoment(order);

	#endregion

	#region Cumulants

	/// <summary>Calculates the cumulant of the specified order.</summary>
	[Pure]
	public T Cumulant(int order)
		=> T.CreateSaturating(_functions.Cumulant(order));

	/// <summary>Calculates the natural logarithm of the cumulant.</summary>
	[Pure]
	public T LogCumulant(int order)
		=> _functions.LogCumulant(order);

	/// <summary>Calculates the cumulant after standardization.</summary>
	[Pure]
	public T StandardizedCumulant(int order)
		=> _functions.StandardizedCumulant(order);

	/// <summary>Calculates the natural logarithm of the standardized cumulant.</summary>
	[Pure]
	public T LogStandardizedCumulant(int order)
		=> _functions.LogStandardizedCumulant(order);

	#endregion

	#region Object Methods

	/// <inheritdoc />
	[Pure]
	public override string ToString()
		=> $"LogNormal Distribution [Location = {Location}, Scale = {Scale}]";

	/// <inheritdoc />
	[Pure]
	public override bool Equals(object? obj) => obj is LogNormalDistribution<T> other
												&& Location.Equals(other.Location)
												&& Scale.Equals(other.Scale);

	/// <inheritdoc />
	[Pure]
	public override int GetHashCode()
		=> HashCode.Combine(typeof(LogNormalDistribution<T>), Location, Scale);

	#endregion
}
