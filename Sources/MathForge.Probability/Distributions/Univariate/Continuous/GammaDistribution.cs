using System.Numerics;
using MathForge.Characteristics.Entropy;
using MathForge.Characteristics.GeneratingFunctions;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Modality.Sets;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Functions.Gamma;
using MathForge.Numerical.Functions.Specials.Gamma;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Sampling.Continuous;

namespace MathForge.Distributions.Univariate.Continuous;

[Categories("Distributions", "Univariate", "Continuous", "Semibounded")]
public sealed partial class GammaDistribution<T>
    : ContinuousDistribution<T>,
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

    public GammaDistribution() : this(Two, T.One) { }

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

    public T Shape { get; }

    public T Scale { get; }

    public T Rate => T.One / Scale;

    public bool IsStandard => Scale == T.One;

    public bool IsExponential => Shape == T.One;

    #region Characteristics

    public T Minimum => T.Zero;

    public T Maximum => T.PositiveInfinity;

    public T Mean => Shape * Scale;

    public override T Median => IsExponential ? Scale * T.Log(Two) : base.Median;

    public T Mode => Shape > T.One ? (Shape - T.One) * Scale : T.Zero;

    public T Variance => StandardDeviation * StandardDeviation;

    public T StandardDeviation => T.Sqrt(Shape) * Scale;

    public T Skewness => Two / T.Sqrt(Shape);

    public T ExcessKurtosis => Six / Shape;

    public T Kurtosis => ExcessKurtosis + Three;

    public T DifferentialEntropy => T.CreateSaturating(StandardGammaFunctions.DifferentialEntropy(_shape) + _logScale);

    public IModalSet<T> ModalSet { get; }

    public UnivariateMoments<T> Moments => new(Mean, Variance, Skewness, ExcessKurtosis);

    public bool Contains(T value) => T.IsFinite(value) && value >= T.Zero;

    #endregion

    #region Sampling

    public override T Sample(IRandom random)
    {
        ArgumentNullException.ThrowIfNull(random);

        return GammaSampler.Sample(random, Shape, Scale);
    }

    #endregion

    #region Probability Functions

    public override T ProbabilityDensity(T x)
    {
        var logDensity = CalculateLogDensity(x);

        return T.CreateSaturating(Math.Exp(logDensity));
    }

    public override T LogProbabilityDensity(T x)
    {
        return T.CreateSaturating(CalculateLogDensity(x));
    }

    public override T CumulativeDistribution(T x)
    {
        return T.CreateSaturating(StandardGammaFunctions.CumulativeDistribution(_shape, Standardize(x)));
    }

    public T LogCumulativeDistribution(T x)
    {
        return T.CreateSaturating(StandardGammaFunctions.LogCumulativeDistribution(_shape, Standardize(x)));
    }

    public override T Quantile(T p)
    {
        ValidateProbability(p);

        if (p == T.Zero)
            return Minimum;

        if (p == T.One)
            return Maximum;

        if (IsExponential)
            return -Scale * T.LogP1(-p);

        var quantile = StandardGammaFunctions.Quantile(_shape, double.CreateChecked(p));

        return T.CreateSaturating(quantile * _scale);
    }

    private double CalculateLogDensity(T x)
    {
        if (T.IsNaN(x))
            return double.NaN;

        if (x < T.Zero || T.IsPositiveInfinity(x))
            return double.NegativeInfinity;

        if (x == T.Zero)
        {
            if (Shape < T.One)
                return double.PositiveInfinity;

            if (Shape > T.One)
                return double.NegativeInfinity;

            return -_logScale;
        }

        var value = double.CreateChecked(x);
        var z = value / _scale;

        var logZ = z > 0.0 && double.IsFinite(z)
            ? Math.Log(z)
            : Math.Log(value) - _logScale;

        return StandardGammaFunctions.LogProbabilityDensity(_shape, z, logZ, _logGamma) - _logScale;
    }

    #endregion

    #region Reliability

    public T SurvivalFunction(T x)
    {
        return T.CreateSaturating(StandardGammaFunctions.SurvivalFunction(_shape, Standardize(x)));
    }

    public T LogSurvivalFunction(T x)
    {
        return T.CreateSaturating(StandardGammaFunctions.LogSurvivalFunction(_shape, Standardize(x)));
    }

    public T HazardFunction(T x)
    {
        return T.CreateSaturating(Math.Exp(CalculateLogHazard(x)));
    }

    public T LogHazardFunction(T x)
    {
        return T.CreateSaturating(CalculateLogHazard(x));
    }

    public T CumulativeHazardFunction(T x)
    {
        return -LogSurvivalFunction(x);
    }

    private double CalculateLogHazard(T x)
    {
        if (T.IsNaN(x))
            return double.NaN;

        if (x < T.Zero)
            return double.NegativeInfinity;

        if (IsExponential || T.IsPositiveInfinity(x))
            return -_logScale;

        return StandardGammaFunctions.LogHazardFunction(_shape, Standardize(x)) - _logScale;
    }

    #endregion

    #region Moments

    public T RawMoment(int order)
    {
        MathArgumentException.ThrowIfNegative(order);

        switch (order)
        {
            case 0: return T.One;
            case 1: return Mean;
            default:
            {
                var logMoment = StandardGammaFunctions.LogRawMoment(_shape, order) + order * _logScale;
                return T.CreateSaturating(Math.Exp(logMoment));
            }
        }
    }

    public T CentralMoment(int order)
    {
        MathArgumentException.ThrowIfNegative(order);

        switch (order)
        {
            case 0: return T.One;
            case 1: return T.Zero;
            case 2: return Variance;
            default:
            {
                var logMoment = StandardGammaFunctions.LogCentralMoment(_shape, order) + order * _logScale;
                return T.CreateSaturating(Math.Exp(logMoment));
            }
        }
    }

    public T StandardizedMoment(int order)
    {
        MathArgumentException.ThrowIfNegative(order);

        return T.CreateSaturating(StandardGammaFunctions.StandardizedMoment(_shape, order));
    }

    public T Cumulant(int order)
    {
        MathArgumentException.ThrowIfNegativeOrZero(order);

        switch (order)
        {
            case 1: return Mean;
            case 2: return Variance;
            default:
            {
                var logCumulant = Math.Log(_shape) + order * _logScale + LogGammaFunction.Calculate(order);
                return T.CreateSaturating(Math.Exp(logCumulant));
            }
        }
    }

    #endregion

    #region Generating Functions

    public T MomentGeneratingFunction(T t)
    {
        return T.Exp(LogMomentGeneratingFunction(t));
    }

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

    #region Transformations

    private double Standardize(T x)
    {
        return double.CreateChecked(x) / _scale;
    }

    #endregion

    #region Equality

    public override string ToString()
    {
        return $"Gamma Distribution [Shape = {Shape}, Scale = {Scale}]";
    }

    public override bool Equals(object? obj)
    {
        return obj is GammaDistribution<T> other && Shape.Equals(other.Shape) && Scale.Equals(other.Scale);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(typeof(GammaDistribution<T>), Shape, Scale);
    }

    #endregion
}