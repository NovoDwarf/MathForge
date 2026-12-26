using MathForge.Numerical.SpecialFunctions.Beta;
using MathForge.Numerical.SpecialFunctions.Gamma;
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
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Continuous.Beta;

/// <summary>
/// Represents the Kumaraswamy distribution on the unit interval.
/// </summary>
/// <typeparam name="T">The floating-point numeric type.</typeparam>
[Categories("Distributions", "Univariate", "Continuous", "Bounded")]
[UsedImplicitly]
public sealed class KumaraswamyDistribution<T> : ContinuousDistribution<T>, IQuartiles<T>, IIntervalSupport<T>, IRawMoments<T>, IModalDistribution<T>, IDifferentialEntropy<T>, IHazardFunction<T>
    where T : IFloatingPointIeee754<T>
{
    /// <summary>
    /// Creates the uniform special case.
    /// </summary>
    public KumaraswamyDistribution() : this(T.One, T.One) { }

    /// <summary>
    /// Creates a distribution with two positive shape parameters.
    /// </summary>
    public KumaraswamyDistribution(T alpha, T beta)
    {
        MathGuard.ThrowIfNotPositiveFinite(alpha);
        MathGuard.ThrowIfNotPositiveFinite(beta);
        
        Alpha = alpha;
        Beta = beta;
    }

    /// <summary>First shape.</summary>
    public T Alpha { get; }
   
    /// <summary>Second shape.</summary>
    public T Beta { get; }
    
    /// <summary>Gets the first quartile.</summary>
    public T FirstQuartile => Quantile(Fractions<T>.Quarter);

    /// <summary>Gets the third quartile.</summary>
    public T ThirdQuartile => Quantile(Fractions<T>.ThreeQuarters);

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

    /// <summary>Gets the expected value.</summary>
    public T Mean => RawMoment(1);
    
    /// <summary>Gets the variance.</summary>
    public T Variance => T.Max(T.Zero, T.FusedMultiplyAdd(-Mean, Mean, RawMoment(2)));
   
    /// <summary>Gets the standard deviation.</summary>
    public T StandardDeviation => T.Sqrt(Variance);

    /// <inheritdoc />
    public T RawMoment(int order)
    {
        MathGuard.ThrowIfNegative(order);
       
        if (order == 0)
            return T.One;
       
        var shift = T.CreateChecked(order) / Alpha;
       
        if (T.IsPositiveInfinity(shift)) 
            return T.Zero;
       
        return T.Exp(LogBetaRatioFunction.Calculate(T.One, Beta, shift));
    }

    /// <summary>Gets all points that maximize the density.</summary>
    public IModalSet<T> ModalSet
    {
        get
        {
            if (Alpha == T.One && Beta == T.One)
                return new IntervalModalSet<T>(Support);
            
            if (Alpha < T.One && Beta < T.One)
                return new FiniteModalSet<T>([T.Zero, T.One]);
           
            if (Alpha <= T.One && Beta >= T.One)
                return new SingletonModalSet<T>(T.Zero);
           
            if (Alpha >= T.One && Beta <= T.One)
                return new SingletonModalSet<T>(T.One);
           
            var ratio = (T.One - T.One / Alpha) / (Beta - T.One / Alpha);
            return new SingletonModalSet<T>(T.Pow(ratio, T.One / Alpha));
        }
    }

    /// <summary>Gets the differential entropy.</summary>
    public T DifferentialEntropy
    {
        get
        {
            var harmonic = DigammaFunction.Calculate(Beta + T.One) - DigammaFunction.Calculate(T.One);
            return (T.One - T.One / Alpha) * harmonic + (T.One - T.One / Beta) - T.Log(Alpha) - T.Log(Beta);
        }
    }

    /// <summary>
    /// Determines whether an outcome is within the support.
    /// </summary>
    public bool Contains(T x)
        => Support.Contains(x);
    
    /// <inheritdoc />
    public override T LogProbabilityDensity(T x)
    {
        if (T.IsNaN(x)) 
            return T.NaN;
       
        if (x < T.Zero || x > T.One) 
            return T.NegativeInfinity;
       
        if (x == T.Zero)
            return Alpha < T.One ? T.PositiveInfinity : Alpha > T.One ? T.NegativeInfinity : T.Log(Beta);
       
        if (x == T.One)
            return Beta < T.One ? T.PositiveInfinity : Beta > T.One ? T.NegativeInfinity : T.Log(Alpha);
       
        var logX = T.Log(x);
        var logTail = LogPowerTail(logX);
        var tailTerm = Beta == T.One ? T.Zero : (Beta - T.One) * logTail;
       
        return T.Log(Alpha) + T.Log(Beta) + (Alpha - T.One) * logX + tailTerm;
    }

    /// <inheritdoc />
    public override T ProbabilityDensity(T x) => T.Exp(LogProbabilityDensity(x));
   
    /// <inheritdoc />
    public override T CumulativeDistribution(T x)
    {
        if (x <= T.Zero)
            return T.Zero;
        
        if (x >= T.One) 
            return T.One;
        
        return -T.ExpM1(Beta * LogPowerTail(T.Log(x)));
    }

    private T LogPowerTail(T logX)
    {
        var logPower = Alpha * logX;
        return logPower == T.Zero ? T.Log(Alpha) + T.Log(-logX) : LogMath.LogOneMinusExp(logPower);
    }

    /// <inheritdoc />
    public override T Quantile(T p)
    {
        ValidateProbability(p);
        
        if (p == T.Zero || p == T.One)
            return p;
        
        var logSurvival = T.LogP1(-p);
        var logPower = logSurvival / Beta;
        var logRoot = logPower == T.Zero ? T.Log(-logSurvival) - T.Log(Beta) : LogMath.LogOneMinusExp(logPower);
        
        return T.Exp(logRoot / Alpha);
    }

    /// <inheritdoc />
    public T LogSurvivalFunction(T x)
        => x <= T.Zero ? T.Zero : x >= T.One ? T.NegativeInfinity : Beta * LogPowerTail(T.Log(x));
    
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
   
    /// <inheritdoc />
    public override T LogCumulativeDistribution(T x)
    {
        if (x <= T.Zero) 
            return T.NegativeInfinity;
        
        if (x >= T.One) 
            return T.Zero;
        
        return LogMath.LogOneMinusExp(LogSurvivalFunction(x));
    }
}
