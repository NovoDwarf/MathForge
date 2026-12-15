using System.Numerics;
using MathForge.Characteristics.Entropy;
using MathForge.Characteristics.GeneratingFunctions;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Modality.Sets;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Numerical.SpecialFunctions.Gamma;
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
	where T : IFloatingPointIeee754<T>
{
	private static readonly T Two = Numbers<T>.Two;
	private static readonly T Three = Numbers<T>.Three;
	private readonly double _shape;
	private readonly double _rate;
	private readonly double _logRate;
	private readonly double _logGamma;

	/// <summary>Initializes the default parameters.</summary>
	public ErlangDistribution() : this(2, T.One) { }

	/// <summary>Initializes the waiting time for a fixed number of events in a Poisson process.</summary>
	public ErlangDistribution(int shape, T rate)
	{
		MathArgumentException.ThrowIfNegativeOrZero(shape);

		MathArgumentException.ThrowIfNotFinite(rate);
		MathArgumentException.ThrowIfNegativeOrZero(rate);

		Shape = shape;
		Rate = rate;

		_shape = shape;
		_rate = double.CreateChecked(rate);

		_logRate = Math.Log(_rate);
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
	public bool IsStandard => Rate == T.One;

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
	public bool Contains(T value) => T.IsFinite(value) && value >= T.Zero;

	#endregion

	#region Characteristics

	/// <summary>The expected value.</summary>
	public T Mean => T.CreateSaturating(_shape / _rate);

	/// <inheritdoc />
	public override T Median => IsExponential ? T.Log(Two) / Rate : base.Median;

	/// <summary>A point at which the density or mass is maximal.</summary>
	public T Mode => T.CreateSaturating((_shape - 1.0) / _rate);

	/// <summary>The second central moment.</summary>
	public T Variance
	{
		get
		{
			var deviation = Math.Sqrt(_shape) / _rate;

			return T.CreateSaturating(deviation * deviation);
		}
	}

	/// <summary>The square root of the variance.</summary>
	public T StandardDeviation => T.CreateSaturating(Math.Sqrt(_shape) / _rate);

	/// <summary>The third standardized moment.</summary>
	public T Skewness => T.CreateSaturating(2.0 / Math.Sqrt(_shape));

	/// <summary>The fourth standardized moment minus three.</summary>
	public T ExcessKurtosis => T.CreateSaturating(6.0 / _shape);

	/// <summary>The fourth standardized moment.</summary>
	public T Kurtosis => ExcessKurtosis + Three;

	/// <summary>The differential entropy.</summary>
	public T DifferentialEntropy => T.CreateSaturating(StandardGammaFunctions.DifferentialEntropy(_shape) - _logRate);

	/// <summary>The set of modes.</summary>
	public IModalSet<T> ModalSet { get; }

	/// <summary>The mean, variance, skewness and excess kurtosis.</summary>
	public UnivariateMoments<T> Moments => new(Mean, Variance, Skewness, ExcessKurtosis);

	#endregion

	/// <inheritdoc />
	public override T Sample(IRandom random)
		=> ErlangSampler.Sample(random, Shape, Rate);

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
		=> T.CreateSaturating(StandardGammaFunctions.StandardizedMoment(_shape, order));

	/// <summary>Calculates the cumulant of the specified order.</summary>
	[Pure]
	public T Cumulant(int order)
		=> GammaMoments.Cumulant(_shape, -_logRate, order, Mean, Variance);

	#region Generating Functions

	/// <summary>Evaluates the expectation of exp(tX).</summary>
	[Pure]
	public T MomentGeneratingFunction(T t)
		=> T.CreateSaturating(Math.Exp(EvaluateLogMgf(t)));

	/// <summary>Calculates the natural logarithm of the moment generating function.</summary>
	[Pure]
	public T LogMomentGeneratingFunction(T t)
		=> T.CreateSaturating(EvaluateLogMgf(t));

	private double EvaluateLogMgf(T t)
	{
		if (T.IsNaN(t))
			return double.NaN;

		if (t >= Rate)
			return double.PositiveInfinity;

		if (T.IsNegativeInfinity(t))
			return double.NegativeInfinity;

		if (t == T.Zero)
			return 0.0;

		var value = double.CreateChecked(t);
		var ratio = value / _rate;

		if (double.IsNegativeInfinity(ratio))
			return _shape * (_logRate - Math.Log(-value));

		if (ratio > 0.5)
			return _shape * (_logRate - Math.Log(_rate - value));

		return -_shape * double.LogP1(-ratio);
	}

	#endregion

	#region Transformations

	/// <summary>Maps a value to standard coordinates.</summary>
	[Pure]
	public T Standardize(T x)
		=> T.CreateSaturating(StandardizeCore(x));

	/// <summary>Maps a standardized value back to the original coordinates.</summary>
	[Pure]
	public T Destandardize(T x)
		=> T.CreateSaturating(double.CreateChecked(x) / _rate);

	#endregion

	private double StandardizeCore(T x)
		=> _rate * double.CreateChecked(x);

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
