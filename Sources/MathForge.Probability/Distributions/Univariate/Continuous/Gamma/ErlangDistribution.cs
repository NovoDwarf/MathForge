using System.Numerics;
using MathForge.Characteristics.Entropy;
using MathForge.Characteristics.GeneratingFunctions;
using MathForge.Characteristics.Modality.Sets;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Numerical.SpecialFunctions.Gamma;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Continuous.Gamma;

/// <summary>Represents the waiting time for a fixed number of events in a Poisson process.</summary>
/// <typeparam name="T">The floating-point type used in calculations.</typeparam>
[Categories("Distributions", "Univariate", "Continuous", "Semibounded")]
[UsedImplicitly]
public sealed partial class ErlangDistribution<T> : ContinuousDistribution<T>,
	IUnivariateMoments<T>,
	IRawMoments<T>,
	ICentralMoments<T>,
	IStandardizedMoments<T>,
	ICumulants<T>,
	ILowerBoundedSupport<T>,
	IMode<T>,
	IHazardFunction<T>,
	ILogMomentGeneratingFunction<T>,
	IDifferentialEntropy<T>
	where T : IFloatingPointIeee754<T>, IMinMaxValue<T>
{
	private static readonly T Two = Numbers<T>.Two;
	private static readonly T Three = Numbers<T>.Three;
	private readonly T _shape;
	private readonly T _rate;
	private readonly T _logRate;
	private readonly T _logGamma;

	/// <summary>Initializes the default parameters.</summary>
	public ErlangDistribution() : this(2, T.One) { }

	/// <summary>Initializes the waiting time for a fixed number of events in a Poisson process.</summary>
	public ErlangDistribution(int shape, T rate)
	{
		MathGuard.ThrowIfNegativeOrZero(shape);

		MathGuard.ThrowIfNotFinite(rate);
		MathGuard.ThrowIfNegativeOrZero(rate);

		Shape = shape;
		Rate = rate;

		_shape = T.CreateChecked(shape);
		_rate = rate;

		_logRate = T.Log(_rate);
		_logGamma = LogGammaFunction.Calculate(_shape);

		ModalSet = new SingletonModalSet<T>(Mode);
	}

	/// <summary>The shape parameter.</summary>
	public int Shape { get; }

	/// <summary>The rate parameter.</summary>
	public T Rate { get; }

	/// <summary>The scale parameter.</summary>
	public T Scale => T.One / Rate;

	#region Classification

	/// <summary>Whether the parameters give the standard form of the law.</summary>
	public bool IsStandard => NumericUtils.AreEqual(Rate, T.One);

	/// <summary>Whether the law reduces to one exponential waiting time.</summary>
	public bool IsExponential => Shape == 1;

	/// <summary>Whether the remaining lifetime is independent of elapsed time.</summary>
	public bool IsMemoryless => Shape == 1;

	#endregion

	#region Support

	/// <summary>The lower support bound.</summary>
	public T Minimum => T.Zero;

	/// <summary>The upper support bound.</summary>
	public T Maximum => T.PositiveInfinity;

	/// <summary>Checks whether the value belongs to the support.</summary>
	[Pure]
	public bool Contains(T value) => T.IsFinite(value) && NumericUtils.GreaterThanOrEqual(value, T.Zero);

	#endregion

	#region Characteristics

	/// <summary>The expected value.</summary>
	public T Mean => _shape / _rate;

	/// <inheritdoc />
	public override T Median => IsExponential ? T.Log(Two) / Rate : base.Median;

	/// <summary>A point at which the density or mass is maximal.</summary>
	public T Mode => (_shape - T.One) / _rate;

	/// <summary>The second central moment.</summary>
	public T Variance
	{
		get
		{
			var deviation = T.Sqrt(_shape) / _rate;

			return deviation * deviation;
		}
	}

	/// <summary>The square root of the variance.</summary>
	public T StandardDeviation => T.Sqrt(_shape) / _rate;

	/// <summary>The third standardized moment.</summary>
	public T Skewness => Numbers<T>.Two / T.Sqrt(_shape);

	/// <summary>The fourth standardized moment minus three.</summary>
	public T ExcessKurtosis => Numbers<T>.Six / _shape;

	/// <summary>The fourth standardized moment.</summary>
	public T Kurtosis => ExcessKurtosis + Three;

	/// <summary>The differential entropy.</summary>
	public T DifferentialEntropy => StandardGammaFunctions.DifferentialEntropy(_shape) - _logRate;

	/// <summary>The set of modes.</summary>
	public IModalSet<T> ModalSet { get; }

	/// <summary>The mean, variance, skewness and excess kurtosis.</summary>
	public UnivariateMoments<T> Moments => new(Mean, Variance, Skewness, ExcessKurtosis);

	#endregion

	/// <inheritdoc />
	public override T Sample(IRandom random)
		=> ErlangSampler<T>.Sample(random, Shape, Rate);

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public T RawMoment(int order)
		=> GammaMoments.RawMoment(_shape, -_logRate, order, Mean);

	/// <summary>Calculates the moment about the mean of the specified order.</summary>
	[Pure]
	public T CentralMoment(int order)
		=> GammaMoments.CentralMoment(_shape, -_logRate, order, Variance);

	/// <summary>Calculates the moment of the centered and standardized variable.</summary>
	[Pure]
	public T StandardizedMoment(int order)
		=> StandardGammaFunctions.StandardizedMoment(_shape, order);

	/// <summary>Calculates the cumulant of the specified order.</summary>
	[Pure]
	public T Cumulant(int order)
		=> GammaMoments.Cumulant(_shape, -_logRate, order, Mean, Variance);

	#region Generating Functions

	/// <summary>Evaluates the expectation of exp(tX).</summary>
	[Pure]
	public T MomentGeneratingFunction(T t)
		=> T.Exp(EvaluateLogMgf(t));

	/// <summary>Calculates the natural logarithm of the moment generating function.</summary>
	[Pure]
	public T LogMomentGeneratingFunction(T t)
		=> EvaluateLogMgf(t);

	private T EvaluateLogMgf(T t)
	{
		if (T.IsNaN(t))
			return T.NaN;

		if (NumericUtils.GreaterThanOrEqual(t, Rate))
			return T.PositiveInfinity;

		if (T.IsNegativeInfinity(t))
			return T.NegativeInfinity;

		if (NumericUtils.AreEqual(t, T.Zero))
			return T.Zero;

		var value = t;
		var ratio = value / _rate;

		if (T.IsNegativeInfinity(ratio))
			return _shape * (_logRate - T.Log(-value));

		if (NumericUtils.GreaterThan(ratio, Fractions<T>.Half))
			return _shape * (_logRate - T.Log(_rate - value));

		return -_shape * T.LogP1(-ratio);
	}

	#endregion

	#region Transformations

	/// <summary>Maps a value to standard coordinates.</summary>
	[Pure]
	public T Standardize(T x)
		=> StandardizeCore(x);

	/// <summary>Maps a standardized value back to the original coordinates.</summary>
	[Pure]
	public T Destandardize(T x)
		=> x / _rate;

	#endregion

	private T StandardizeCore(T x)
		=> _rate * x;

	#region Object Methods

	/// <inheritdoc />
	[Pure]
	public override string ToString()
		=> $"Erlang Distribution [Shape = {Shape}, Rate = {Rate}]";

	/// <inheritdoc />
	[Pure]
	public override bool Equals(object? obj)
		=> obj is ErlangDistribution<T> other && Shape == other.Shape && Rate.Equals(other.Rate);

	/// <inheritdoc />
	[Pure]
	public override int GetHashCode()
		=> HashCode.Combine(typeof(ErlangDistribution<T>), Shape, Rate);

	#endregion
}
