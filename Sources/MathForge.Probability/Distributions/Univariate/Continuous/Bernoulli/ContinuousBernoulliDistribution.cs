using System.Numerics;
using MathForge.Core.Attributes;
using MathForge.Characteristics.Quantiles;
using MathForge.Characteristics.Support;
using MathForge.Intervals;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Modality.Sets;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Entropy;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Continuous.Bernoulli;

/// <summary>
/// Represents the continuous Bernoulli law on [0, 1] with parameter in (0, 1).
/// </summary>
/// <typeparam name="T">The floating-point numeric type.</typeparam>
[Categories("Distributions", "Univariate", "Continuous", "Bounded")]
[UsedImplicitly]
public sealed class ContinuousBernoulliDistribution<T> : ContinuousDistribution<T>,
    IQuartiles<T>, 
    IUnivariateMoments<T>, 
    IIntervalSupport<T>,
    IModalDistribution<T>, 
    IDifferentialEntropy<T>,
    IHazardFunction<T>
    where T : IFloatingPointIeee754<T>
{
    private readonly T _logOdds;

    /// <summary>
    /// Creates the uniform special case.
    /// </summary>
    public ContinuousBernoulliDistribution() : this(T.CreateChecked(0.5)) { }

    /// <summary>
    /// Creates a continuous Bernoulli distribution.
    /// </summary>
    public ContinuousBernoulliDistribution(T probability)
    {
        MathGuard.ThrowIfNotOpenProbability(probability);
        Probability = probability;
        _logOdds = T.Log(probability) - T.LogP1(-probability);
    }

    /// <summary>Shape parameter (not the mean).</summary>
    public T Probability { get; }

    /// <summary>Gets the first quartile.</summary>
    public T FirstQuartile => Quantile(T.CreateChecked(0.25));

    /// <summary>Gets the third quartile.</summary>
    public T ThirdQuartile => Quantile(T.CreateChecked(0.75));

    /// <summary>Gets the interquartile range.</summary>
    public T InterquartileRange => ThirdQuartile - FirstQuartile;

    /// <summary>Gets the lower boundary of the support.</summary>
    public T Minimum => T.Zero;

    /// <summary>Gets the upper boundary of the support.</summary>
    public T Maximum => T.One;

    /// <summary>Gets the support interval.</summary>
    public Interval<T> Support => Interval.Closed(Minimum, Maximum);

    /// <summary>Indicates that the support has finite boundaries.</summary>
    public bool IsBounded => true;

    /// <summary>Gets all modes of the distribution.</summary>
    public IModalSet<T> ModalSet => _logOdds == T.Zero ? new IntervalModalSet<T>(Support) : new SingletonModalSet<T>(_logOdds < T.Zero ? T.Zero : T.One);

    /// <summary>Indicates whether the density is symmetric.</summary>
    public bool IsSymmetric => _logOdds == T.Zero;

    /// <summary>Gets the expected value.</summary>
    public T Mean => T.CreateChecked(0.5) + CenteredMean;

    // Near the uniform limit, derivatives of the log-partition function are evaluated using their Bernoulli-number series to avoid subtracting poles.
    private T CenteredMean
    {
        get
        {
            var a = T.Abs(_logOdds);
            var square = a * a;
           
            var centered = a <= T.CreateChecked(0.5)
                ? a * T.FusedMultiplyAdd(T.FusedMultiplyAdd(T.FusedMultiplyAdd(T.FusedMultiplyAdd(T.FusedMultiplyAdd(T.FusedMultiplyAdd(T.FusedMultiplyAdd(T.CreateChecked(-3.3896802963225827e-13), square, T.CreateChecked(1.3382536530684679e-11)), square, T.CreateChecked(-5.2841901386874932e-10)), square, T.CreateChecked(2.08767569878681e-08)), square, T.CreateChecked(-8.2671957671957675e-07)), square, T.CreateChecked(3.3068783068783071e-05)), square, T.CreateChecked(-0.0013888888888888889)), square, T.CreateChecked(0.083333333333333329))
                : -T.One / T.ExpM1(-a) - T.One / a - T.CreateChecked(0.5);
            
            return T.CopySign(centered, _logOdds);
        }
    }

    /// <summary>Gets the variance.</summary>
    public T Variance
    {
        get
        {
            var a = T.Abs(_logOdds);
            var square = a * a;
           
            if (a <= T.CreateChecked(0.5))
                return T.FusedMultiplyAdd(T.FusedMultiplyAdd(T.FusedMultiplyAdd(T.FusedMultiplyAdd(T.FusedMultiplyAdd(T.FusedMultiplyAdd(T.FusedMultiplyAdd(T.CreateChecked(-5.0845204444838747e-12), square, T.CreateChecked(1.7397297489890083e-10)), square, T.CreateChecked(-5.8126091525562429e-09)), square, T.CreateChecked(1.8789081289081288e-07)), square, T.CreateChecked(-5.7870370370370367e-06)), square, T.CreateChecked(0.00016534391534391533)), square, T.CreateChecked(-0.0041666666666666666)), square, T.CreateChecked(0.083333333333333329));
            
            var tail = T.Exp(-a);
            var denominator = -T.ExpM1(-a);
            
            return (T.One / a) / a - (tail / denominator) / denominator;
        }
    }

    private T ThirdCumulant
    {
        get
        {
            var a = T.Abs(_logOdds);
            var square = a * a;
            var tail = T.Exp(-a);
            var denominator = -T.ExpM1(-a);
           
            var cumulant = a <= T.CreateChecked(0.5)
                ? a * T.FusedMultiplyAdd(T.FusedMultiplyAdd(T.FusedMultiplyAdd(T.FusedMultiplyAdd(T.FusedMultiplyAdd(T.FusedMultiplyAdd(T.CreateChecked(-7.1183286222774244e-11), square, T.CreateChecked(2.08767569878681e-09)), square, T.CreateChecked(-5.8126091525562424e-08)), square, T.CreateChecked(1.5031265031265031e-06)), square, T.CreateChecked(-3.4722222222222222e-05)), square, T.CreateChecked(0.00066137566137566134)), square, T.CreateChecked(-0.0083333333333333332))
                : ((tail / denominator) * (T.One + tail) / denominator) / denominator - ((T.CreateChecked(2) / a) / a) / a;
           
            return _logOdds < T.Zero ? -cumulant : cumulant;
        }
    }

    private T FourthCumulant
    {
        get
        {
            var a = T.Abs(_logOdds);
            var square = a * a;
            
            if (a <= T.CreateChecked(0.5))
                return T.FusedMultiplyAdd(T.FusedMultiplyAdd(T.FusedMultiplyAdd(T.FusedMultiplyAdd(T.FusedMultiplyAdd(T.FusedMultiplyAdd(T.CreateChecked(-9.2538272089606509e-10), square, T.CreateChecked(2.296443268665491e-08)), square, T.CreateChecked(-5.2313482373006185e-07)), square, T.CreateChecked(1.0521885521885522e-05)), square, T.CreateChecked(-0.00017361111111111112)), square, T.CreateChecked(0.001984126984126984)), square, T.CreateChecked(-0.0083333333333333332));
           
            var tail = T.Exp(-a);
            var denominator = -T.ExpM1(-a);
           
            return (((T.CreateChecked(6) / a) / a) / a) / a - (((tail / denominator) * (T.One + T.CreateChecked(4) * tail + tail * tail) / denominator) / denominator) / denominator;
        }
    }

    /// <summary>Gets the standard deviation.</summary>
    public T StandardDeviation => T.Sqrt(Variance);
    
    /// <summary>Gets the standardized third moment.</summary>
    public T Skewness => ((ThirdCumulant / StandardDeviation) / StandardDeviation) / StandardDeviation;
   
    /// <summary>Gets the excess kurtosis.</summary>
    public T ExcessKurtosis => (FourthCumulant / Variance) / Variance;
   
    /// <summary>Gets the kurtosis.</summary>
    public T Kurtosis => ExcessKurtosis + T.CreateChecked(3);
    
    /// <summary>Gets the univariate moment characteristics.</summary>
    public UnivariateMoments<T> Moments => new(Mean, Variance, Skewness, ExcessKurtosis);

    /// <summary>Gets the differential entropy.</summary>
    public T DifferentialEntropy => -LogProbabilityDensity(Mean);

    /// <summary>Determines whether an outcome is within the support.</summary>
    public bool Contains(T x) => Support.Contains(x);
    
    /// <inheritdoc />
    public override T LogProbabilityDensity(T x)
    {
        if (T.IsNaN(x)) 
            return T.NaN;
       
        if (x < T.Zero || x > T.One)
            return T.NegativeInfinity;
        
        var a = -T.Abs(_logOdds);
       
        return a == T.Zero ? T.Zero : T.Log(a / T.ExpM1(a)) + a * (_logOdds > T.Zero ? T.One - x : x);
    }

    /// <inheritdoc />
    public override T ProbabilityDensity(T x)
        => T.Exp(LogProbabilityDensity(x));
    
    /// <inheritdoc />
    public override T CumulativeDistribution(T x)
    {
        if (x <= T.Zero) 
            return T.Zero;
        
        if (x >= T.One) 
            return T.One;
        
        return _logOdds == T.Zero ? x : T.Exp(LogCumulativeDistribution(x));
    }

    /// <inheritdoc />
    public override T Quantile(T p)
    {
        ValidateProbability(p);
       
        if (p == T.Zero || p == T.One || _logOdds == T.Zero) 
            return p;
       
        return T.LogP1(p * T.ExpM1(_logOdds)) / _logOdds;
    }
    
    /// <inheritdoc />
    public override T LogCumulativeDistribution(T x)
    {
        if (x <= T.Zero) 
            return T.NegativeInfinity;
       
        if (x >= T.One)
            return T.Zero;
        
        if (_logOdds == T.Zero)
            return T.Log(x);
        
        var a = -T.Abs(_logOdds);
        
        return LogExpm1Product(a, x) - T.Log(-T.ExpM1(a)) + (_logOdds > T.Zero ? a * (T.One - x) : T.Zero);
    }

    /// <inheritdoc />
    public T LogSurvivalFunction(T x)
        => x <= T.Zero ? T.Zero : x >= T.One ? T.NegativeInfinity : LogCumulativeDistributionReflected(x);
    
    /// <inheritdoc />
    public T SurvivalFunction(T x) 
        => T.Exp(LogSurvivalFunction(x));
   
    /// <inheritdoc />
    public T HazardFunction(T x) 
        => T.Exp(LogHazardFunction(x));
   
    /// <inheritdoc />
    public T LogHazardFunction(T x) 
        => x >= T.One ? T.NaN : LogProbabilityDensity(x) - LogSurvivalFunction(x);
    
    /// <inheritdoc />
    public T CumulativeHazardFunction(T x) 
        => -LogSurvivalFunction(x);
    
    private T LogCumulativeDistributionReflected(T x)
    {
        if (_logOdds == T.Zero) 
            return T.LogP1(-x);
        
        var a = -T.Abs(_logOdds);
        
        return LogExpm1Product(a, T.One - x) - T.Log(-T.ExpM1(a)) + (_logOdds < T.Zero ? a * x : T.Zero);
    }

    private static T LogExpm1Product(T a, T x)
    {
        var product = a * x;
        return product == T.Zero ? T.Log(-a) + T.Log(x) : T.Log(-T.ExpM1(product));
    }
}
