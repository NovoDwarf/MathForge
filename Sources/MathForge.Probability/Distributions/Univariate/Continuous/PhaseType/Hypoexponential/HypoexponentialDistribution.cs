using System.Numerics;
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

namespace MathForge.Distributions.Univariate.Continuous.PhaseType.Hypoexponential;

/// <summary>Represents the sum of independent exponential waiting times with possibly repeated rates.</summary>
/// <typeparam name="T">The floating-point type used in calculations.</typeparam>
[Categories("Distributions", "Univariate", "Continuous", "Semibounded", "PhaseType")]
[UsedImplicitly]
public sealed class HypoexponentialDistribution<T> : ContinuousDistribution<T>,
	IUnivariateMoments<T>,
	IRawMoments<T>,
	ICentralMoments<T>,
	IStandardizedMoments<T>,
	IIntervalSupport<T>,
	IModalDistribution<T>,
	IHazardFunction<T>,
	ILogMomentGeneratingFunction<T>,
	ICumulants<T>
	where T : IFloatingPointIeee754<T>, IMinMaxValue<T>
{
	private static readonly Interval<T> SupportInterval = Interval.ClosedOpen(T.Zero, T.PositiveInfinity);
	private readonly HypoexponentialFunctions<T> _functions;
	private readonly Lazy<IModalSet<T>> _modalSet;

	/// <summary>Initializes the default parameters.</summary>
	public HypoexponentialDistribution() : this([Numbers<T>.Two, Fractions<T>.Half]) { }

	/// <summary>Initializes the sum of independent exponential waiting times with possibly repeated rates.</summary>
	public HypoexponentialDistribution(IReadOnlyList<T> rates)
	{
		MathGuard.ThrowIfNull(rates);
		MathGuard.ThrowIfZero(rates.Count);

		_functions = new HypoexponentialFunctions<T>(rates);

		Moments = _functions.Moments;
		Rates = _functions.Rates;

		_modalSet = new Lazy<IModalSet<T>>(() => new SingletonModalSet<T>(Mode));
	}

	/// <summary>The exponential rates.</summary>
	public IReadOnlyList<T> Rates { get; }

	/// <summary>The number of sequential phases.</summary>
	public int StageCount => _functions.StageCount;

	/// <summary>The smallest active rate.</summary>
	public T MinimumRate => _functions.MinimumRate;

	/// <summary>The largest active rate.</summary>
	public T MaximumRate => _functions.MaximumRate;

	#region Classification

	/// <summary>Whether the law reduces to one exponential waiting time.</summary>
	public bool IsExponential => _functions.IsExponential;

	/// <summary>Whether all stages have the same rate.</summary>
	public bool IsErlang => _functions.IsErlang;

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

	/// <summary>The standard deviation divided by the mean.</summary>
	public T CoefficientOfVariation => _functions.CoefficientOfVariation;

	/// <summary>The mean, variance, skewness and excess kurtosis.</summary>
	public UnivariateMoments<T> Moments { get; }

	/// <summary>The set of modes.</summary>
	public IModalSet<T> ModalSet => _modalSet.Value;

	#endregion

	/// <inheritdoc />
	public override T Sample(IRandom random)
		=> HypoexponentialSampler<T>.Sample(random, _functions.Rates, IsErlang);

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

	#region Cumulants

	/// <summary>Calculates the cumulant of the specified order.</summary>
	[Pure]
	public T Cumulant(int order)
		=> _functions.Cumulant(order);

	/// <summary>Calculates the natural logarithm of the cumulant.</summary>
	[Pure]
	public T LogCumulant(int order)
		=> _functions.LogCumulant(order);

	/// <summary>Calculates the cumulant after standardization.</summary>
	[Pure]
	public T StandardizedCumulant(int order)
		=> _functions.StandardizedCumulant(order);

	#endregion

	#region Generating Functions

	/// <summary>Evaluates the expectation of exp(tX).</summary>
	[Pure]
	public T MomentGeneratingFunction(T t)
		=> _functions.MomentGeneratingFunction(t);

	/// <summary>Calculates the natural logarithm of the moment generating function.</summary>
	[Pure]
	public T LogMomentGeneratingFunction(T t)
		=> _functions.LogMomentGeneratingFunction(t);

	/// <summary>Evaluates the logarithm of the moment generating function.</summary>
	[Pure]
	public T CumulantGeneratingFunction(T t)
		=> _functions.CumulantGeneratingFunction(t);

	/// <summary>Evaluates the expectation of exp(−sX).</summary>
	[Pure]
	public T LaplaceTransform(T s)
		=> _functions.LaplaceTransform(s);

	/// <summary>Calculates the natural logarithm of the laplace transform.</summary>
	[Pure]
	public T LogLaplaceTransform(T s)
		=> _functions.LogLaplaceTransform(s);

	#endregion

	#region Object Methods

	/// <inheritdoc />
	[Pure]
	public override string ToString()
		=> $"Hypoexponential Distribution [Rates = [{string.Join(", ", Rates)}]]";

	/// <inheritdoc />
	[Pure]
	public override bool Equals(object? obj)
		=> obj is HypoexponentialDistribution<T> other && _functions.Rates.SequenceEqual(other._functions.Rates);

	/// <inheritdoc />
	[Pure]
	public override int GetHashCode()
	{
		var hash = new HashCode();

		hash.Add(typeof(HypoexponentialDistribution<T>));

		foreach (var rate in _functions.Rates)
			hash.Add(rate);

		return hash.ToHashCode();
	}

	#endregion
}
