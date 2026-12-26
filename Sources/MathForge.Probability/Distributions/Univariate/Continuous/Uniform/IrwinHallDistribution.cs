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

namespace MathForge.Distributions.Univariate.Continuous.Uniform;

/// <summary>Represents the sum of independent standard uniform variables.</summary>
/// <typeparam name="T">The floating-point type used in calculations.</typeparam>
[Categories("Distributions", "Univariate", "Continuous", "Bounded")]
[UsedImplicitly]
public sealed class IrwinHallDistribution<T> : ContinuousDistribution<T>,
	IUnivariateMoments<T>,
	IRawMoments<T>,
	ICentralMoments<T>,
	IStandardizedMoments<T>,
	IIntervalSupport<T>,
	IModalDistribution<T>,
	IHazardFunction<T>,
	ILogMomentGeneratingFunction<T>,
	ICumulants<T>
	where T : IFloatingPointIeee754<T>
{
	private static readonly T Half = Fractions<T>.Half;
	private readonly IrwinHallFunctions<T> _functions;

	/// <summary>Initializes the default parameters.</summary>
	public IrwinHallDistribution() : this(1) { }

	/// <summary>Initializes the sum of independent standard uniform variables.</summary>
	public IrwinHallDistribution(int n)
	{
		MathGuard.ThrowIfNegativeOrZero(n);

		var maximum = T.CreateSaturating(n);

		MathGuard.ThrowIfNotFinite(maximum);
		MathGuard.ThrowIfNotEquals(maximum, T.CreateChecked(n));

		N = n;
		Maximum = maximum;

		_functions = new IrwinHallFunctions<T>(n);
		Moments = _functions.Moments;

		Support = Interval.Closed(T.Zero, Maximum);
		ModalSet = IsUniform ? new IntervalModalSet<T>(Support) : new SingletonModalSet<T>(Mean);
	}

	/// <summary>The number of independent uniform terms.</summary>
	public int N { get; }

	/// <summary>Whether all supported values have the same density or mass.</summary>
	public bool IsUniform => N == 1;

	#region Support

	/// <summary>The lower support bound.</summary>
	public T Minimum => T.Zero;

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

	/// <summary>The mean, variance, skewness and excess kurtosis.</summary>
	public UnivariateMoments<T> Moments { get; }

	/// <summary>The set of modes.</summary>
	public IModalSet<T> ModalSet { get; }

	#endregion

	/// <inheritdoc />
	public override T Sample(IRandom random)
		=> IsUniform ? random.NextFloatingPoint<T>() : IrwinHallSampler.Sample<T>(random, N);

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

		if (IsUniform)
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
		=> $"Irwin-Hall Distribution [N = {N}]";

	/// <inheritdoc />
	[Pure]
	public override bool Equals(object? obj)
		=> obj is IrwinHallDistribution<T> other && N == other.N;

	/// <inheritdoc />
	[Pure]
	public override int GetHashCode()
		=> HashCode.Combine(typeof(IrwinHallDistribution<T>), N);

	#endregion
}
