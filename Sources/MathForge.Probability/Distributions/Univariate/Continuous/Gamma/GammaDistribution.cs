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

/// <summary>Represents the gamma distribution parameterized by shape and scale.</summary>
/// <typeparam name="T">The floating-point type used in calculations.</typeparam>
[Categories("Distributions", "Univariate", "Continuous", "Semibounded")]
[UsedImplicitly]
public sealed partial class GammaDistribution<T> : ContinuousDistribution<T>,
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
	private static readonly T Six = Numbers<T>.Six;
	private readonly double _shape;
	private readonly double _scale;
	private readonly double _logScale;
	private readonly double _logGamma;

	/// <summary>Initializes the default parameters.</summary>
	public GammaDistribution() : this(Two, T.One) { }

	/// <summary>Initializes the gamma distribution parameterized by shape and scale.</summary>
	public GammaDistribution(T shape, T scale)
	{
		MathArgumentException.ThrowIfNotFinite(shape);
		MathArgumentException.ThrowIfNegativeOrZero(shape);

		MathArgumentException.ThrowIfNotFinite(scale);
		MathArgumentException.ThrowIfNegativeOrZero(scale);

		Shape = shape;
		Scale = scale;

		_shape = double.CreateChecked(shape);
		_scale = double.CreateChecked(scale);

		_logScale = Math.Log(_scale);
		_logGamma = LogGammaFunction.Calculate(_shape);

		ModalSet = new SingletonModalSet<T>(Mode);
	}
	
	/// <summary>The shape parameter.</summary>
	public T Shape { get; }

	/// <summary>The scale parameter.</summary>
	public T Scale { get; }

	/// <summary>The rate parameter.</summary>
	public T Rate => T.One / Scale;
	
	#region Classification

	/// <summary>Whether the parameters give the standard form of the law.</summary>
	public bool IsStandard => Scale == T.One;

	/// <summary>Whether the law reduces to one exponential waiting time.</summary>
	public bool IsExponential => Shape == T.One;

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
	public T Mean => Shape * Scale;

	/// <inheritdoc />
	public override T Median => IsExponential ? Scale * T.Log(Two) : base.Median;

	/// <summary>A point at which the density or mass is maximal.</summary>
	public T Mode => Shape > T.One ? (Shape - T.One) * Scale : T.Zero;

	/// <summary>The second central moment.</summary>
	public T Variance => StandardDeviation * StandardDeviation;

	/// <summary>The square root of the variance.</summary>
	public T StandardDeviation => T.Sqrt(Shape) * Scale;

	/// <summary>The third standardized moment.</summary>
	public T Skewness => Two / T.Sqrt(Shape);

	/// <summary>The fourth standardized moment minus three.</summary>
	public T ExcessKurtosis => Six / Shape;

	/// <summary>The fourth standardized moment.</summary>
	public T Kurtosis => ExcessKurtosis + Three;

	/// <summary>The differential entropy.</summary>
	public T DifferentialEntropy => T.CreateSaturating(StandardGammaFunctions.DifferentialEntropy(_shape) + _logScale);

	/// <summary>The set of modes.</summary>
	public IModalSet<T> ModalSet { get; }

	/// <summary>The mean, variance, skewness and excess kurtosis.</summary>
	public UnivariateMoments<T> Moments => new(Mean, Variance, Skewness, ExcessKurtosis);

	#endregion

	/// <inheritdoc />
	public override T Sample(IRandom random)
	{
		ArgumentNullException.ThrowIfNull(random);
		return GammaSampler.Sample(random, Shape, Scale);
	}

	/// <summary>Calculates the moment about zero of the specified order.</summary>
	[Pure]
	public T RawMoment(int order)
		=> GammaMoments.RawMoment(_shape, _logScale, order, Mean);

	/// <summary>Calculates the moment about the mean of the specified order.</summary>
	[Pure]
	public T CentralMoment(int order)
		=> GammaMoments.CentralMoment(_shape, _logScale, order, Variance);

	/// <summary>Calculates the moment of the centered and standardized variable.</summary>
	[Pure]
	public T StandardizedMoment(int order)
		=> T.CreateSaturating(StandardGammaFunctions.StandardizedMoment(_shape, order));

	/// <summary>Calculates the cumulant of the specified order.</summary>
	[Pure]
	public T Cumulant(int order)
		=> GammaMoments.Cumulant(_shape, _logScale, order, Mean, Variance);

	#region Generating Functions

	/// <summary>Evaluates the expectation of exp(tX).</summary>
	[Pure]
	public T MomentGeneratingFunction(T t)
		=> T.Exp(LogMomentGeneratingFunction(t));

	/// <summary>Calculates the natural logarithm of the moment generating function.</summary>
	[Pure]
	public T LogMomentGeneratingFunction(T t)
	{
		if (T.IsNaN(t))
			return T.NaN;

		if (t == T.Zero)
			return T.Zero;

		if (T.IsNegativeInfinity(t))
			return T.NegativeInfinity;

		if (T.IsPositiveInfinity(t))
			return T.PositiveInfinity;

		var argument = _scale * double.CreateChecked(t);

		if (argument >= 1.0)
			return T.PositiveInfinity;

		if (!double.IsNegativeInfinity(argument))
			return T.CreateSaturating(-_shape * double.LogP1(-argument));

		var logArgument = _logScale + Math.Log(-double.CreateChecked(t));

		return T.CreateSaturating(-_shape * logArgument);

	}

	#endregion

	private double Standardize(T x)
		=> double.CreateChecked(x) / _scale;

	#region Object Methods

	/// <inheritdoc />
	[Pure]
	public override string ToString()
		=> $"Gamma Distribution [Shape = {Shape}, Scale = {Scale}]";

	/// <inheritdoc />
	[Pure]
	public override bool Equals(object? obj)
		=> obj is GammaDistribution<T> other && Shape.Equals(other.Shape) && Scale.Equals(other.Scale);

	/// <inheritdoc />
	[Pure]
	public override int GetHashCode()
		=> HashCode.Combine(typeof(GammaDistribution<T>), Shape, Scale);

	#endregion
}
