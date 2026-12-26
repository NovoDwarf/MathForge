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
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Continuous.Wigner;

/// <summary>Represents the Wigner semicircle distribution centered at zero.</summary>
/// <typeparam name="T">The floating-point type used in calculations.</typeparam>
[Categories("Distributions", "Univariate", "Continuous", "Bounded")]
public sealed class WignerSemicircleDistribution<T> :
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
	private static readonly IModalSet<T> ZeroModalSet = new SingletonModalSet<T>(T.Zero);
	private readonly WignerSemicircleFunctions<T> _functions;

	/// <summary>Initializes the default parameters.</summary>
	public WignerSemicircleDistribution() : this(T.One) { }

	/// <summary>Initializes the Wigner semicircle distribution centered at zero.</summary>
	public WignerSemicircleDistribution(T radius)
	{
		MathGuard.ThrowIfNotFinite(radius);
		MathGuard.ThrowIfNegativeOrZero(radius);

		Radius = radius;

		_functions = new WignerSemicircleFunctions<T>(radius);

		Moments = _functions.Moments;
		Support = Interval.Closed(-Radius, Radius);
	}

	/// <summary>The radius of the semicircle.</summary>
	public T Radius { get; }

	#region Classification

	/// <summary>Whether the parameters give the standard form of the law.</summary>
	public bool IsStandard => NumericUtils.AreEqual(Radius, T.One);

	/// <summary>Whether the distribution is symmetric.</summary>
	public bool IsSymmetric => true;

	#endregion

	#region Support

	/// <summary>The lower support bound.</summary>
	public T Minimum => -Radius;

	/// <summary>The upper support bound.</summary>
	public T Maximum => Radius;

	/// <summary>The interval of possible values.</summary>
	public Interval<T> Support { get; }

	/// <summary>Checks whether the value belongs to the support.</summary>
	[Pure]
	public bool Contains(T value) => Support.Contains(value);

	#endregion

	#region Characteristics

	/// <summary>The expected value.</summary>
	public T Mean => T.Zero;

	/// <inheritdoc />
	public override T Median => T.Zero;

	/// <summary>A point at which the density or mass is maximal.</summary>
	public T Mode => T.Zero;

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

	/// <summary>The largest value of the density.</summary>
	public T PeakDensity => _functions.PeakDensity;

	/// <summary>The differential entropy.</summary>
	public T DifferentialEntropy => _functions.DifferentialEntropy;

	/// <summary>The mean, variance, skewness and excess kurtosis.</summary>
	public UnivariateMoments<T> Moments { get; }

	/// <summary>The set of modes.</summary>
	public IModalSet<T> ModalSet => ZeroModalSet;

	#endregion

	/// <inheritdoc />
	public override T Sample(IRandom random)
	{
		MathGuard.ThrowIfNull(random);
		return WignerSemicircleSampler.Sample(random, Radius);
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
			return T.Zero;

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

	#region Transformations

	/// <summary>Maps a value to normalized coordinates.</summary>
	[Pure]
	public T Normalize(T x)
		=> x / Radius;

	/// <summary>Restores a value from normalized coordinates.</summary>
	[Pure]
	public T Denormalize(T x)
		=> x * Radius;

	#endregion

	#region Object Methods

	/// <inheritdoc />
	[Pure]
	public override string ToString()
		=> $"Wigner Semicircle Distribution [Radius = {Radius}]";

	/// <inheritdoc />
	[Pure]
	public override bool Equals(object? obj) 
		=> obj is WignerSemicircleDistribution<T> other && Radius.Equals(other.Radius);

	/// <inheritdoc />
	[Pure]
	public override int GetHashCode() 
		=> HashCode.Combine(typeof(WignerSemicircleDistribution<T>), Radius);

	#endregion
}
