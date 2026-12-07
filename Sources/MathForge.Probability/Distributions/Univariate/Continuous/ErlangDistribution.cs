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
public sealed partial class ErlangDistribution<T>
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

    private readonly double _shape;
    private readonly double _rate;
    private readonly double _logRate;
    private readonly double _logGamma;

    public ErlangDistribution() : this(2, T.One) { }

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

    public int Shape { get; }

    public T Rate { get; }

    public T Scale => T.One / Rate;

    public bool IsStandard => Rate == T.One;

    public bool IsExponential => Shape == 1;

    public bool IsMemoryless => Shape == 1;

    #region Characteristics

    public T Minimum => T.Zero;

    public T Maximum => T.PositiveInfinity;

    public T Mean => T.CreateSaturating(_shape / _rate);

    public override T Median => IsExponential ? T.Log(Two) / Rate : base.Median;

    public T Mode => T.CreateSaturating((_shape - 1.0) / _rate);

    public T Variance
    {
        get
        {
            var deviation = Math.Sqrt(_shape) / _rate;

            return T.CreateSaturating(deviation * deviation);
        }
    }

    public T StandardDeviation => T.CreateSaturating(Math.Sqrt(_shape) / _rate);

    public T Skewness => T.CreateSaturating(2.0 / Math.Sqrt(_shape));

    public T ExcessKurtosis => T.CreateSaturating(6.0 / _shape);

    public T Kurtosis => ExcessKurtosis + Three;

    public T DifferentialEntropy => T.CreateSaturating(StandardGammaFunctions.DifferentialEntropy(_shape) - _logRate);

    public IModalSet<T> ModalSet { get; }

    public UnivariateMoments<T> Moments => new(Mean, Variance, Skewness, ExcessKurtosis);

    public bool Contains(T value) => T.IsFinite(value) && value >= T.Zero;

    #endregion

    #region Sampling

    public override T Sample(IRandom random)
    {
        return ErlangSampler.Sample(random, Shape, Rate);
    }

    #endregion

    #region Probability Functions

    public override T Quantile(T p)
    {
        ValidateProbability(p);

        if (p == T.Zero)
            return Minimum;

        if (p == T.One)
            return Maximum;

        if (IsExponential)
            return -T.LogP1(-p) / Rate;

        var quantile = StandardGammaFunctions.Quantile(
            _shape, double.CreateChecked(p));

        return T.CreateSaturating(quantile / _rate);
    }

    public override T ProbabilityDensity(T x)
    {
        return T.CreateSaturating(Math.Exp(EvaluateLogDensity(x)));
    }

    public override T LogProbabilityDensity(T x)
    {
        return T.CreateSaturating(EvaluateLogDensity(x));
    }

    public override T CumulativeDistribution(T x)
    {
        return T.CreateSaturating(StandardGammaFunctions.CumulativeDistribution(_shape, StandardizeCore(x)));
    }

    public T LogCumulativeDistribution(T x)
    {
        if (T.IsNaN(x))
            return T.NaN;

        if (x <= T.Zero)
            return T.NegativeInfinity;

        var z = StandardizeCore(x);
        
        if (z != 0.0) 
            return T.CreateSaturating(StandardGammaFunctions.LogCumulativeDistribution(_shape, z));
        
        var logZ = _logRate + Math.Log(double.CreateChecked(x));

        return T.CreateSaturating(_shape * logZ - LogGammaFunction.Calculate(_shape + 1.0));

    }

    private double EvaluateLogDensity(T x)
    {
        if (T.IsNaN(x))
            return double.NaN;

        if (x < T.Zero || T.IsPositiveInfinity(x))
            return double.NegativeInfinity;

        if (x == T.Zero)
        {
            return IsExponential
                ? _logRate
                : double.NegativeInfinity;
        }

        var value = double.CreateChecked(x);
        var z = _rate * value;

        if (double.IsPositiveInfinity(z))
            return double.NegativeInfinity;

        if (IsExponential)
            return _logRate - z;

        var logZ = z > 0.0
            ? Math.Log(z)
            : _logRate + Math.Log(value);

        return _logRate + StandardGammaFunctions.LogProbabilityDensity(_shape, z, logZ, _logGamma);
    }

    #endregion

    #region Reliability

    public T SurvivalFunction(T x)
    {
        return T.CreateSaturating(StandardGammaFunctions.SurvivalFunction(_shape, StandardizeCore(x)));
    }

    public T LogSurvivalFunction(T x)
    {
        return T.CreateSaturating(StandardGammaFunctions.LogSurvivalFunction(_shape, StandardizeCore(x)));
    }

    public T HazardFunction(T x)
    {
        if (T.IsNaN(x))
            return T.NaN;

        if (x < T.Zero)
            return T.Zero;

        if (IsExponential || T.IsPositiveInfinity(x))
            return Rate;

        return T.CreateSaturating(Math.Exp(EvaluateLogHazard(x)));
    }

    public T LogHazardFunction(T x)
    {
        return T.CreateSaturating(EvaluateLogHazard(x));
    }

    public T CumulativeHazardFunction(T x)
    {
        return -LogSurvivalFunction(x);
    }

    private double EvaluateLogHazard(T x)
    {
        if (T.IsNaN(x))
            return double.NaN;

        if (x < T.Zero)
            return double.NegativeInfinity;

        if (IsExponential || T.IsPositiveInfinity(x))
            return _logRate;

        if (x == T.Zero)
            return double.NegativeInfinity;

        var z = StandardizeCore(x);

        if (z == 0.0)
            return EvaluateLogDensity(x);

        return _logRate + StandardGammaFunctions.LogHazardFunction(_shape, z);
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
                var logMoment = StandardGammaFunctions.LogRawMoment(_shape, order) - order * _logRate;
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
                var logMoment = StandardGammaFunctions.LogCentralMoment(_shape, order) - order * _logRate;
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
                var logCumulant = Math.Log(_shape) + LogGammaFunction.Calculate(order) - order * _logRate;
                return T.CreateSaturating(Math.Exp(logCumulant));
            }
        }
    }

    #endregion

    #region Generating Functions

    public T MomentGeneratingFunction(T t)
    {
        return T.CreateSaturating(Math.Exp(EvaluateLogMgf(t)));
    }

    public T LogMomentGeneratingFunction(T t)
    {
        return T.CreateSaturating(EvaluateLogMgf(t));
    }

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

    public T Standardize(T x)
    {
        return T.CreateSaturating(StandardizeCore(x));
    }

    public T Destandardize(T x)
    {
        return T.CreateSaturating(double.CreateChecked(x) / _rate);
    }

    private double StandardizeCore(T x)
    {
        return _rate * double.CreateChecked(x);
    }

    #endregion

    #region Equality

    public override string ToString()
    {
        return $"Erlang Distribution [Shape = {Shape}, Rate = {Rate}]";
    }

    public override bool Equals(object? obj)
    {
        return obj is ErlangDistribution<T> other && Shape == other.Shape && Rate.Equals(other.Rate);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(typeof(ErlangDistribution<T>), Shape, Rate);
    }

    #endregion
}