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
using MathForge.Numerics.Exceptions;
using MathForge.Numerical.RootFinding;
using MathForge.Numerics.Constants;

namespace MathForge.Distributions.Univariate.Continuous.RaisedCosine;

/// <summary>
/// Represents the raised cosine density on [location - scale, location + scale].
/// </summary>
/// <typeparam name="T">The floating-point numeric type.</typeparam>
[Categories("Distributions", "Univariate", "Continuous", "Bounded")]
public class RaisedCosineDistribution<T> : ContinuousDistribution<T>, 
    IQuartiles<T>, IIntervalSupport<T>, 
    IUnivariateMoments<T>, 
    IMode<T>,
    IDifferentialEntropy<T>,
    IHazardFunction<T>
    where T : IFloatingPointIeee754<T>
{
    /// <summary>
    /// Creates a raised cosine law on [-1, 1].
    /// </summary>
    public RaisedCosineDistribution() : this(T.Zero, T.One) { }

    /// <summary>
    /// Creates a raised cosine law with finite location and positive half-width.
    /// </summary>
    public RaisedCosineDistribution(T location, T scale)
    {
        MathGuard.ThrowIfNotFinite(location);
        MathGuard.ThrowIfNotPositiveFinite(scale);
        
        Minimum = location - scale;
        Maximum = location + scale;
        
        MathGuard.ThrowIfNotFinite(Minimum, paramName: nameof(scale));
        MathGuard.ThrowIfNotFinite(Maximum, paramName: nameof(scale));
        MathGuard.ThrowIfLessThanOrEqual(Maximum, Minimum, paramName: nameof(scale));
       
        Location = location;
        Scale = scale;
    }

    /// <summary>Center of the density.</summary>
    public T Location { get; }
    
    /// <summary>Half-width of the support.</summary>
    public T Scale { get; }
    
    /// <summary>Lower bound.</summary>
    public T Minimum { get; }
    
    /// <summary>Upper bound.</summary>
    public T Maximum { get; }
    
    /// <summary>Expected value.</summary>
    public T Mean => Location;
    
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

    /// <summary>Gets the variance.</summary>
    public T Variance => Scale * (T.One / Numbers<T>.Three - Numbers<T>.Two / (T.Pi * T.Pi)) * Scale;

    /// <summary>Gets the third standardized moment.</summary>
    public T Skewness => T.Zero;

    /// <summary>Gets the excess kurtosis.</summary>
    public T ExcessKurtosis => (T.One / Numbers<T>.Five- Numbers<T>.Four / (T.Pi * T.Pi) + T.CreateChecked(24) / T.Pow(T.Pi, Numbers<T>.Four)) / T.Pow(T.One / Numbers<T>.Three - Numbers<T>.Two / (T.Pi * T.Pi), Numbers<T>.Two) - Numbers<T>.Three;

    /// <summary>Gets the kurtosis.</summary>
    public T Kurtosis => ExcessKurtosis + Numbers<T>.Three;

    /// <summary>Gets the univariate moment characteristics.</summary>
    public UnivariateMoments<T> Moments => new(Mean, Variance, Skewness, ExcessKurtosis);

    /// <summary>Gets the mode.</summary>
    public T Mode => Location;

    /// <summary>Gets the set of modes.</summary>
    public IModalSet<T> ModalSet => new SingletonModalSet<T>(Mode);

    /// <summary>Gets the differential entropy.</summary>
    public T DifferentialEntropy => T.Log(Scale) + Numbers<T>.Two * T.Log(Numbers<T>.Two) - T.One;

    /// <summary>Indicates that the density is symmetric.</summary>
    public bool IsSymmetric => true;

    /// <summary>
    /// Determines whether an outcome is within the support.
    /// </summary>
    public bool Contains(T x) 
        => Support.Contains(x);
    
    /// <inheritdoc />
    public override T Median => Location;

    /// <inheritdoc />
    public override T ProbabilityDensity(T x) 
        => T.Exp(LogProbabilityDensity(x));

    /// <inheritdoc />
    public override T LogProbabilityDensity(T x)
    {
        if (x <= Minimum || x >= Maximum) 
            return T.NegativeInfinity;
        
        var distance = x > Location ? Maximum - x : x - Minimum;
        var angle = T.Pi * (distance / Scale) / Numbers<T>.Two;
        // Near a boundary the sine of the distance is more accurate than the cosine of the displacement.
       
        var logSine = angle == T.Zero
            ? T.Log(distance) - T.Log(Scale) + T.Log(T.Pi / Numbers<T>.Two)
            : T.Log(T.Sin(angle));
       
        return Numbers<T>.Two * logSine - T.Log(Scale);
    }
    
    /// <inheritdoc />
    public override T CumulativeDistribution(T x) 
        => T.Exp(LogCumulativeDistribution(x));

    /// <inheritdoc />
    public override T LogCumulativeDistribution(T x)
    {
        if (x <= Minimum) 
            return T.NegativeInfinity;
        
        if (x >= Maximum)
            return T.Zero;
       
        if (x == Location) 
            return -T.Log(Numbers<T>.Two);
       
        return x > Location ? LogMath.LogOneMinusExp(LogTail(Maximum - x)) : LogTail(x - Minimum);
    }

    /// <inheritdoc />
    public T LogSurvivalFunction(T x)
    {
        if (x <= Minimum) 
            return T.Zero;
        
        if (x >= Maximum) 
            return T.NegativeInfinity;
        
        if (x == Location) 
            return -T.Log(Numbers<T>.Two);
       
        return x < Location ? LogMath.LogOneMinusExp(LogTail(x - Minimum)) : LogTail(Maximum - x);
    }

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
    public override T Quantile(T p)
    {
        ValidateProbability(p);
        
        if (p == T.Zero) 
            return Minimum;
        
        if (p == T.One) 
            return Maximum;
        
        if (p == Fractions<T>.Half)
            return Location;
       
        return p < Fractions<T>.Half
            ? Bisection.LowerBoundRepresentable(x => LogCumulativeDistribution(x) >= T.Log(p), Minimum, Location)
            : Bisection.LowerBoundRepresentable(x => LogSurvivalFunction(x) <= T.LogP1(-p), Location, Maximum);
    }
    
    private T LogTail(T distance)
    {
        var angle = T.Pi * (distance / Scale);
       
        if (angle >= Fractions<T>.Quarter) 
            return T.Log(angle - T.Sin(angle)) - T.Log(Numbers<T>.Two * T.Pi);
       
        var square = angle * angle;
        var coefficient = T.CreateChecked(1d / 6) + square * (T.CreateChecked(-1d / 120)
                                                              + square * (T.CreateChecked(1d / 5040) + square * (T.CreateChecked(-1d / 362880)
                                                                  + square * T.CreateChecked(1d / 39916800))));
        var logAngle = T.Log(T.Pi) + T.Log(distance) - T.Log(Scale);
       
        return Numbers<T>.Three * logAngle + T.Log(coefficient) - T.Log(Numbers<T>.Two * T.Pi);
    }
}
