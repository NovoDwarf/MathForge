using System.Numerics;
using MathForge.Characteristics.Entropy;
using MathForge.Characteristics.GeneratingFunctions;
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
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Continuous.Triangular;

/// <summary>Represents the triangular distribution specified by two endpoints and a mode.</summary>
/// <typeparam name="T">The floating-point type used in calculations.</typeparam>
[Categories("Distributions", "Univariate", "Continuous", "Bounded")]
public sealed class TriangularDistribution<T> :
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
	private readonly TriangularFunctions<T> _functions;

	/// <summary>Initializes the default parameters.</summary>
	public TriangularDistribution() : this(T.Zero, Numbers<T>.Ten, Numbers<T>.Five) { }

	/// <summary>Initializes the triangular distribution specified by two endpoints and a mode.</summary>
	public TriangularDistribution(T minimum, T maximum, T mode)
	{
		MathGuard.ThrowIfNotFinite(minimum);

		MathGuard.ThrowIfNotFinite(maximum);
		MathGuard.ThrowIfLessThanOrEqual(maximum, minimum);

		MathGuard.ThrowIfNotFinite(mode);
		MathGuard.ThrowIfNotInRange(mode, Interval.Closed(minimum, maximum));

		Minimum = minimum;
		Maximum = maximum;
		Mode = mode;

		_functions = new TriangularFunctions<T>(minimum, maximum, mode);

		Moments = _functions.Moments;
		Support = Interval.Closed(minimum, maximum);
		ModalSet = new SingletonModalSet<T>(mode);
	}

	/// <summary>The length of the support interval.</summary>
	public T Width => _functions.Width;

	/// <summary>The cumulative probability at the mode.</summary>
	public T ModeProbability => _functions.ModeProbability;

	/// <summary>The survival probability at the mode.</summary>
	public T ComplementaryModeProbability => _functions.ComplementaryModeProbability;

	/// <summary>The slope of the density to the left of the mode.</summary>
	public T LeftSlope => _functions.LeftSlope;

	/// <summary>The slope of the density to the right of the mode.</summary>
	public T RightSlope => _functions.RightSlope;

	#region Classification

	/// <summary>Whether the distribution is symmetric.</summary>
	public bool IsSymmetric => _functions.IsSymmetric;

	/// <summary>Whether the density increases over its support.</summary>
	public bool IsIncreasing => NumericUtils.AreEqual(Mode, Maximum);

	/// <summary>Whether the density decreases over its support.</summary>
	public bool IsDecreasing => NumericUtils.AreEqual(Mode, Minimum);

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

	/// <summary>A point at which the density or mass is maximal.</summary>
	public T Mode { get; }

	/// <summary>The expected value.</summary>
	public T Mean => Moments.Mean;

	/// <inheritdoc />
	public override T Median => IsSymmetric ? Mode : Quantile(Half);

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

	/// <summary>The largest value of the density.</summary>
	public T PeakDensity => _functions.PeakDensity;

	/// <summary>The mean, variance, skewness and excess kurtosis.</summary>
	public UnivariateMoments<T> Moments { get; }

	/// <summary>The set of modes.</summary>
	public IModalSet<T> ModalSet { get; }

	#endregion

	/// <inheritdoc />
	public override T Sample(IRandom random)
	{
		MathGuard.ThrowIfNull(random);
		return _functions.Quantile(random.NextFloatingPoint<T>());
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

		if (IsSymmetric && NumericUtils.AreEqual(p, Half))
			return Mode;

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

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public T RawMoment(int order) 
		=> _functions.RawMoment(order);

	/// <summary>Calculates the moment about the mean of the specified order.</summary>
	[Pure]
	public T CentralMoment(int order) 
		=> _functions.CentralMoment(order);

	/// <summary>Calculates the moment of the centered and standardized variable.</summary>
	[Pure]
	public T StandardizedMoment(int order)
		=> _functions.StandardizedMoment(order);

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
		=> $"Triangular Distribution [Minimum = {Minimum}, Maximum = {Maximum}, Mode = {Mode}]";

	/// <inheritdoc />
	[Pure]
	public override bool Equals(object? obj) 
		=> obj is TriangularDistribution<T> other && Minimum.Equals(other.Minimum) && Maximum.Equals(other.Maximum) && Mode.Equals(other.Mode);

	/// <inheritdoc />
	[Pure]
	public override int GetHashCode()
		=> HashCode.Combine(typeof(TriangularDistribution<T>), Minimum, Maximum, Mode);

	#endregion
}
