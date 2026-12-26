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
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Continuous.PhaseType.Hyperexponential;

/// <summary>Represents a probability mixture of exponential waiting times.</summary>
/// <typeparam name="T">The floating-point type used in calculations.</typeparam>
[Categories("Distributions", "Univariate", "Continuous", "Semibounded", "Mixture")]
[UsedImplicitly]
public sealed class HyperexponentialDistribution<T> : ContinuousDistribution<T>,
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
	
	private static readonly IModalSet<T> ZeroModalSet = new SingletonModalSet<T>(T.Zero);
	
	private readonly HyperexponentialFunctions<T> _functions;
	private readonly HyperexponentialSampler<T> _sampler;

	/// <summary>Initializes the default parameters.</summary>
	public HyperexponentialDistribution() : this([Fractions<T>.Half, Fractions<T>.Half], [T.One, Fractions<T>.Tenth]) { }

	/// <summary>Initializes a probability mixture of exponential waiting times.</summary>
	public HyperexponentialDistribution(IReadOnlyList<T> probabilities, IReadOnlyList<T> rates)
	{
		_functions = new HyperexponentialFunctions<T>(probabilities, rates);
		_sampler = HyperexponentialSampler<T>.Create(_functions);
	}

	/// <summary>The probabilities associated with the components or trials.</summary>
	public IReadOnlyList<T> Probabilities => _functions.Probabilities;

	/// <summary>The exponential rates.</summary>
	public IReadOnlyList<T> Rates => _functions.Rates;

	/// <summary>The total number of mixture components.</summary>
	public int ComponentCount => _functions.ComponentCount;

	/// <summary>The number of components with positive weight.</summary>
	public int ActiveComponentCount => _functions.ActiveComponentCount;

	/// <summary>The smallest active rate.</summary>
	public T MinimumRate => _functions.MinimumRate;

	/// <summary>The largest active rate.</summary>
	public T MaximumRate => _functions.MaximumRate;

	/// <summary>Whether the law reduces to one exponential waiting time.</summary>
	public bool IsExponential => _functions.IsExponential;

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

	/// <summary>The standard deviation divided by the mean.</summary>
	public T CoefficientOfVariation => _functions.CoefficientOfVariation;

	/// <summary>The mean, variance, skewness and excess kurtosis.</summary>
	public UnivariateMoments<T> Moments => _functions.Moments;

	/// <summary>The set of modes.</summary>
	public IModalSet<T> ModalSet => ZeroModalSet;

	#endregion

	/// <inheritdoc />
	public override T Sample(IRandom random)
		=> _sampler.Sample(random);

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
		=> $"Hyperexponential Distribution [Probabilities = [{string.Join(", ", Probabilities)}], Rates = [{string.Join(", ", Rates)}]]";

	/// <inheritdoc />
	[Pure]
	public override bool Equals(object? obj)
		=> obj is HyperexponentialDistribution<T> other
		   && _functions.Probabilities.SequenceEqual(other._functions.Probabilities)
		   && _functions.Rates.SequenceEqual(other._functions.Rates);

	/// <inheritdoc />
	[Pure]
	public override int GetHashCode()
	{
		var hash = new HashCode();

		hash.Add(typeof(HyperexponentialDistribution<T>));

		foreach (var probability in _functions.Probabilities)
			hash.Add(probability);

		foreach (var rate in _functions.Rates)
			hash.Add(rate);

		return hash.ToHashCode();
	}

	#endregion
}
