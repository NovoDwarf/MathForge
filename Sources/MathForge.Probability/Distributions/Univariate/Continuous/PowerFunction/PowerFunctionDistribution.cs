using MathForge.Numerics.Logarithmic;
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

namespace MathForge.Distributions.Univariate.Continuous.PowerFunction;

/// <summary>
/// Represents a power-function distribution with positive shape on a finite interval.
/// </summary>
/// <typeparam name="T">The floating-point numeric type.</typeparam>
[Categories("Distributions", "Univariate", "Continuous", "Bounded")]
public class PowerFunctionDistribution<T> : ContinuousDistribution<T>, 
    IQuartiles<T>, IIntervalSupport<T>,
    IUnivariateMoments<T>, 
    IModalDistribution<T>,
    IDifferentialEntropy<T>,
    IHazardFunction<T>
    where T : IFloatingPointIeee754<T>
{
    private readonly T _width;
    private readonly T _logWidth;

    /// <summary>
    /// Creates the uniform special case on [0, 1].
    /// </summary>
    public PowerFunctionDistribution() : this(T.One) { }

    /// <summary>
    /// Creates a power-function distribution on [0, 1].
    /// </summary>
    public PowerFunctionDistribution(T shape) : this(shape, T.Zero, T.One) { }

    /// <summary>
    /// Creates a power-function law with CDF ((x - minimum) / (maximum - minimum))^shape.
    /// </summary>
    public PowerFunctionDistribution(T shape, T minimum, T maximum)
    {
        MathGuard.ThrowIfNotPositiveFinite(shape);
        MathGuard.ThrowIfNotFinite(minimum);
        MathGuard.ThrowIfNotFinite(maximum);
        MathGuard.ThrowIfLessThanOrEqual(maximum, minimum);
        
        _width = maximum - minimum;
        
        MathGuard.ThrowIfNotFinite(_width, paramName: nameof(maximum));
        
        _logWidth = T.Log(_width);
        
        Shape = shape;
        Minimum = minimum;
        Maximum = maximum;
    }

    /// <summary>Shape parameter.</summary>
    public T Shape { get; }
   
    /// <summary>Lower bound.</summary>
    public T Minimum { get; }
   
    /// <summary>Upper bound.</summary>
    public T Maximum { get; }
    
    /// <summary>Expected value.</summary>
    public T Mean => Shape <= T.One
        ? T.FusedMultiplyAdd(_width, Shape / (T.One + Shape), Minimum)
        : Maximum - _width / (T.One + Shape);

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

    /// <summary>Indicates whether the density is uniform and symmetric.</summary>
    public bool IsSymmetric => Shape == T.One;

    /// <summary>Gets the variance.</summary>
    public T Variance => T.Pow(_width / (Shape + T.One) * T.Sqrt(Shape / (Shape + Numbers<T>.Two)), Numbers<T>.Two);

    /// <summary>Gets the third standardized moment.</summary>
    public T Skewness => Numbers<T>.Two * ((T.One - Shape) / (Shape + Numbers<T>.Three)) * (T.Sqrt(Shape + Numbers<T>.Two) / T.Sqrt(Shape));

    /// <summary>Gets the excess kurtosis.</summary>
    public T ExcessKurtosis => Numbers<T>.Six * ((Shape - T.One) / (Shape + Numbers<T>.Three) * ((Shape - T.One) / (Shape + Numbers<T>.Four)) * (T.One + Numbers<T>.Two / Shape) - T.One / (Shape + Numbers<T>.Four));

    /// <summary>Gets the kurtosis.</summary>
    public T Kurtosis => ExcessKurtosis + Numbers<T>.Three;

    /// <summary>Gets the univariate moment characteristics.</summary>
    public UnivariateMoments<T> Moments => new(Mean, Variance, Skewness, ExcessKurtosis);

    /// <summary>Gets the differential entropy.</summary>
    public T DifferentialEntropy => _logWidth - T.Log(Shape) + T.One - T.One / Shape;

    /// <summary>Gets all modes of the distribution.</summary>
    public IModalSet<T> ModalSet => Shape == T.One ? new IntervalModalSet<T>(Support) : new SingletonModalSet<T>(Shape < T.One ? Minimum : Maximum);

    /// <summary>Determines whether an outcome is within the support.</summary>
    public bool Contains(T x) 
        => Support.Contains(x);
    
    /// <inheritdoc />
    public override T LogProbabilityDensity(T x)
    {
        if (T.IsNaN(x))
            return T.NaN;
       
        if (x < Minimum || x > Maximum) 
            return T.NegativeInfinity;
       
        if (x == Minimum && Shape < T.One) 
            return T.PositiveInfinity;
       
        if (x == Minimum && Shape > T.One) 
            return T.NegativeInfinity;
       
        var exponent = Shape == T.One ? T.Zero : (Shape - T.One) * LogNormalized(x);
       
        return T.Log(Shape) - _logWidth + exponent;
    }

    /// <inheritdoc />
    public override T ProbabilityDensity(T x)
        => T.Exp(LogProbabilityDensity(x));
    
    /// <inheritdoc />
    public override T LogCumulativeDistribution(T x)
        => x <= Minimum ? T.NegativeInfinity : x >= Maximum ? T.Zero : Shape * LogNormalized(x);
   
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
        
        var exponent = T.Log(p) / Shape;
        var quantile = exponent > -T.Log(Numbers<T>.Two)
            ? T.FusedMultiplyAdd(_width, -T.Exp(LogMath.LogOneMinusExp(exponent)), Maximum)
            : Minimum + T.Exp(_logWidth + exponent);
       
        return T.Clamp(quantile, Minimum, Maximum);
    }
    
    /// <inheritdoc />
    public T LogSurvivalFunction(T x)
        => x <= Minimum ? T.Zero : x >= Maximum ? T.NegativeInfinity : LogMath.LogOneMinusExp(LogCumulativeDistribution(x));
 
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
    
    private T LogNormalized(T x) => x > T.FusedMultiplyAdd(_width, Fractions<T>.Half, Minimum)
        ? LogMath.LogOneMinusExp(T.Log(Maximum - x) - _logWidth)
        : T.Log(x - Minimum) - _logWidth;
}
