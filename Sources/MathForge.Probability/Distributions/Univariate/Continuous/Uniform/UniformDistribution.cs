using System.Numerics;
using MathForge.Characteristics.Dispersion;
using MathForge.Characteristics.Entropy;
using MathForge.Characteristics.GeneratingFunctions;
using MathForge.Characteristics.Modality.Sets;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Quantiles;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Intervals;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Continuous.Uniform;

/// <summary>Represents a continuous uniform distribution on a bounded interval.</summary>
/// <typeparam name="T">The floating-point type used in calculations.</typeparam>
[Categories("Distributions", "Univariate", "Continuous", "Bounded")]
public sealed class UniformDistribution<T> :
	ContinuousDistribution<T>,
	IUnivariateMoments<T>,
	IRawMoments<T>,
	ICentralMoments<T>,
	IStandardizedMoments<T>,
	IIntervalSupport<T>,
	IModalDistribution<T>,
	IDifferentialEntropy<T>,
	IQuartiles<T>,
	IMedianAbsoluteDeviation<T>,
	IHazardFunction<T>,
	ILogMomentGeneratingFunction<T>,
	ICumulants<T>
	where T : IFloatingPointIeee754<T>
{
	private static readonly T Half = Fractions<T>.Half;
	private readonly UniformFunctions<T> _functions;

	/// <summary>Initializes the default parameters.</summary>
	public UniformDistribution() : this(T.Zero, T.One) { }

	/// <summary>Initializes a continuous uniform distribution on a bounded interval.</summary>
	public UniformDistribution(T minimum, T maximum)
	{
		MathGuard.ThrowIfNotFinite(minimum);
		MathGuard.ThrowIfNotFinite(maximum);
		MathGuard.ThrowIfLessThanOrEqual(maximum, minimum);

		Minimum = minimum;
		Maximum = maximum;

		_functions = new UniformFunctions<T>(minimum, maximum);

		Moments = _functions.Moments;
		Support = Interval.Closed(minimum, maximum);
		ModalSet = new IntervalModalSet<T>(Support);
	}

	/// <summary>The length of the support interval.</summary>
	public T Width => _functions.Width;

	#region Classification

	/// <summary>Whether the parameters give the standard form of the law.</summary>
	public bool IsStandard => NumericUtils.AreEqual(Minimum, T.Zero) && NumericUtils.AreEqual(Maximum, T.One);

	/// <summary>Whether the distribution is symmetric.</summary>
	public bool IsSymmetric => true;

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

	/// <summary>The expected value.</summary>
	public T Mean => Moments.Mean;

	/// <inheritdoc />
	public override T Median => Mean;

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

	/// <summary>The 0.25 quantile.</summary>
	public T FirstQuartile => _functions.FirstQuartile;

	/// <summary>The 0.75 quantile.</summary>
	public T ThirdQuartile => _functions.ThirdQuartile;

	/// <summary>The difference between the third and first quartiles.</summary>
	public T InterquartileRange => _functions.InterquartileRange;

	/// <summary>The median distance from the median.</summary>
	public T MedianAbsoluteDeviation => _functions.MedianAbsoluteDeviation;

	/// <summary>The mean, variance, skewness and excess kurtosis.</summary>
	public UnivariateMoments<T> Moments { get; }

	/// <summary>The set of modes.</summary>
	public IModalSet<T> ModalSet { get; }

	#endregion

	/// <inheritdoc />
	public override T Sample(IRandom random)
	{
		MathGuard.ThrowIfNull(random);

		var u = random.NextFloatingPoint<T>();

		if (IsStandard)
			return u;

		return T.Lerp(Minimum, Maximum, u);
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

		if (IsStandard)
			return p;

		if (NumericUtils.AreEqual(p, Half))
			return Mean;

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
		=> -LogSurvivalFunction(x);

	#endregion

	#region Raw Moments

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public T RawMoment(int order) 
		=> _functions.RawMoment(order);

	/// <summary>Calculates the logarithm of the absolute raw moment.</summary>
	[Pure]
	public T LogAbsoluteRawMoment(int order)
		=> _functions.LogAbsoluteRawMoment(order);

	#endregion

	#region Central Moments

	/// <summary>Calculates the moment about the mean of the specified order.</summary>
	[Pure]
	public T CentralMoment(int order)
		=> _functions.CentralMoment(order);

	/// <summary>Calculates the natural logarithm of the central moment.</summary>
	[Pure]
	public T LogCentralMoment(int order)
		=> _functions.LogCentralMoment(order);

	#endregion

	#region Standardized Moments

	/// <summary>Calculates the moment of the centered and standardized variable.</summary>
	[Pure]
	public T StandardizedMoment(int order) 
		=> _functions.StandardizedMoment(order);

	/// <summary>Calculates the natural logarithm of the standardized moment.</summary>
	[Pure]
	public T LogStandardizedMoment(int order)
		=> _functions.LogStandardizedMoment(order);

	#endregion

	/// <summary>Calculates the cumulant of the specified order.</summary>
	[Pure]
	public T Cumulant(int order) 
		=> _functions.Cumulant(order);

	#region Generating Functions

	/// <summary>Evaluates the expectation of exp(tX).</summary>
	[Pure]
	public T MomentGeneratingFunction(T t)
		=> _functions.MomentGeneratingFunction(t);

	/// <summary>Calculates the natural logarithm of the moment generating function.</summary>
	[Pure]
	public T LogMomentGeneratingFunction(T t)
		=> _functions.LogMomentGeneratingFunction(t);

	#endregion

	#region Object Methods

	/// <inheritdoc />
	[Pure]
	public override string ToString() 
		=> $"Uniform Distribution [Min = {Minimum}, Max = {Maximum}]";

	/// <inheritdoc />
	[Pure]
	public override bool Equals(object? obj) 
		=> obj is UniformDistribution<T> other
		   && Minimum.Equals(other.Minimum)
		   && Maximum.Equals(other.Maximum);

	/// <inheritdoc />
	[Pure]
	public override int GetHashCode() 
		=> HashCode.Combine(typeof(UniformDistribution<T>), Minimum, Maximum);

	#endregion
}
