using System.Numerics;
using MathForge.Numerics.Logarithmic;
using MathForge.Core.Attributes;
using MathForge.Characteristics.Quantiles;
using MathForge.Characteristics.Support;
using MathForge.Intervals;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Modality.Sets;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Entropy;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Continuous.Reciprocal;

/// <summary>
/// Represents the log-uniform distribution over a positive finite interval.
/// </summary>
/// <typeparam name="T">The floating-point numeric type.</typeparam>
[Categories("Distributions", "Univariate", "Continuous", "Bounded")]
public class ReciprocalDistribution<T> : ContinuousDistribution<T>, 
    IQuartiles<T>, 
    IIntervalSupport<T>, 
    IRawMoments<T>, 
    IMode<T>,
    IDifferentialEntropy<T>,
    IHazardFunction<T>
    where T : IFloatingPointIeee754<T>
{
    private readonly T _logMinimum;
    private readonly T _logWidth;

    /// <summary>
    /// Creates a log-uniform distribution over [1, e].
    /// </summary>
    public ReciprocalDistribution() : this(T.One, T.E) { }

    /// <summary>
    /// Creates a distribution over the specified positive bounds.
    /// </summary>
    public ReciprocalDistribution(T minimum, T maximum)
    {
        MathGuard.ThrowIfNotPositiveFinite(minimum);
        MathGuard.ThrowIfNotPositiveFinite(maximum);
        MathGuard.ThrowIfLessThanOrEqual(maximum, minimum);
       
        Minimum = minimum;
        Maximum = maximum;
      
        _logMinimum = T.Log(minimum);
        _logWidth = LogRatio(maximum, minimum);
    }

    /// <summary>Lower bound.</summary>
    public T Minimum { get; }
    
    /// <summary>Upper bound.</summary>
    public T Maximum { get; }
    
    /// <summary>Gets the first quartile.</summary>
    public T FirstQuartile => Quantile(Fractions<T>.Quarter);

    /// <summary>Gets the third quartile.</summary>
    public T ThirdQuartile => Quantile(Fractions<T>.ThreeQuarters);

    /// <summary>Gets the interquartile range.</summary>
    public T InterquartileRange => ThirdQuartile - FirstQuartile;

    /// <summary>Gets the support interval.</summary>
    public Interval<T> Support => Interval.Closed(Minimum, Maximum);

    /// <summary>Indicates that the support has finite boundaries.</summary>
    public bool IsBounded => true;

    /// <summary>Gets the mode.</summary>
    public T Mode => Minimum;

    /// <summary>Gets the set of modes.</summary>
    public IModalSet<T> ModalSet => new SingletonModalSet<T>(Mode);

    /// <summary>Gets the differential entropy.</summary>
    public T DifferentialEntropy => (_logMinimum + T.Log(Maximum)) / Numbers<T>.Two + T.Log(_logWidth);

    /// <summary>Gets the expected value.</summary>
    public T Mean => (Maximum - Minimum) / _logWidth;

    /// <summary>Determines whether an outcome is within the support.</summary>
    public bool Contains(T x)
        => Support.Contains(x);
    
    /// <inheritdoc />
    public T RawMoment(int order)
    {
        MathGuard.ThrowIfNegative(order);
        
        if (order == 0) 
            return T.One;
        
        var n = T.CreateChecked(order);
       
        return T.Exp(n * T.Log(Maximum) + LogMath.LogOneMinusExp(-n * _logWidth) - T.Log(n) - T.Log(_logWidth));
    }
    
    /// <inheritdoc />
    public override T LogProbabilityDensity(T x) => x < Minimum || x > Maximum
        ? T.NegativeInfinity : -T.Log(x) - T.Log(_logWidth);
    
    /// <inheritdoc />
    public override T ProbabilityDensity(T x)
        => T.Exp(LogProbabilityDensity(x));
   
    /// <inheritdoc />
    public override T CumulativeDistribution(T x)
        => T.Exp(LogCumulativeDistribution(x));
    
    /// <inheritdoc />
    public override T Quantile(T p)
    {
        ValidateProbability(p);
        
        if (p == T.Zero) 
            return Minimum;
        
        if (p == T.One) 
            return Maximum;
        
        if ((T.One - p) * _logWidth < Fractions<T>.Half)
            return T.Clamp(T.FusedMultiplyAdd(Maximum, -T.Exp(LogMath.LogOneMinusExp(-(T.One - p) * _logWidth)), Maximum), Minimum, Maximum);
       
        var exponent = p * _logWidth;
        var relative = T.Exp(LogMath.LogExpM1(exponent));
        var value = T.IsFinite(relative) ? T.FusedMultiplyAdd(Minimum, relative, Minimum) : T.Exp(_logMinimum + exponent);
       
        return T.Clamp(value, Minimum, Maximum);
    }
    
    /// <inheritdoc />
    public T LogSurvivalFunction(T x)
        => x <= Minimum ? T.Zero : x >= Maximum ? T.NegativeInfinity : T.Log(LogRatio(Maximum, x)) - T.Log(_logWidth);
   
    /// <inheritdoc />
    public T SurvivalFunction(T x)
        => T.Exp(LogSurvivalFunction(x));
   
    /// <inheritdoc />
    public T HazardFunction(T x) 
        => T.Exp(LogHazardFunction(x));
    
    /// <inheritdoc />
    public T LogHazardFunction(T x)
        => x >= Maximum ? T.NaN : LogProbabilityDensity(x) - LogSurvivalFunction(x);
    
    /// <inheritdoc />
    public T CumulativeHazardFunction(T x)
        => -LogSurvivalFunction(x);
    
    /// <inheritdoc />
    public override T LogCumulativeDistribution(T x)
    {
        if (x <= Minimum) 
            return T.NegativeInfinity;
       
        if (x >= Maximum) 
            return T.Zero;
        
        var lower = LogRatio(x, Minimum);
        var upper = LogRatio(Maximum, x);
        
        return lower <= upper
            ? T.Log(lower) - T.Log(_logWidth)
            : LogMath.LogOneMinusExp(T.Log(upper) - T.Log(_logWidth));
    }
    
    private static T LogRatio(T x, T minimum) 
        => LogMath.LogRatio(x, minimum);
}
