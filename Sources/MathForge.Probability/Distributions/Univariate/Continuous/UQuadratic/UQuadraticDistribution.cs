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

namespace MathForge.Distributions.Univariate.Continuous.UQuadratic;

/// <summary>
/// Represents the symmetric U-quadratic law on a finite interval.
/// </summary>
/// <typeparam name="T">The floating-point numeric type.</typeparam>
[Categories("Distributions", "Univariate", "Continuous", "Bounded")]
public class UQuadraticDistribution<T> : ContinuousDistribution<T>, 
    IQuartiles<T>, 
    IIntervalSupport<T>, 
    IUnivariateMoments<T>,
    IModalDistribution<T>,
    IDifferentialEntropy<T>,
    IHazardFunction<T>
    where T : IFloatingPointIeee754<T>
{
    private readonly T _width;

    /// <summary>
    /// Creates the U-quadratic law on [0, 1].
    /// </summary>
    public UQuadraticDistribution() : this(T.Zero, T.One) { }

    /// <summary>
    /// Creates the symmetric quadratic density on the specified interval.
    /// </summary>
    public UQuadraticDistribution(T minimum, T maximum)
    {
        MathGuard.ThrowIfNotFinite(minimum);
        MathGuard.ThrowIfNotFinite(maximum);
        MathGuard.ThrowIfLessThanOrEqual(maximum, minimum);
       
        _width = maximum - minimum;
        
        MathGuard.ThrowIfNotFinite(_width, paramName: nameof(maximum));
        
        Minimum = minimum;
        Maximum = maximum;
    }

    /// <summary>Lower bound.</summary>
    public T Minimum { get; }
   
    /// <summary>Upper bound.</summary>
    public T Maximum { get; }
   
    /// <summary>Expected value.</summary>
    public T Mean => T.FusedMultiplyAdd(_width, Fractions<T>.Half, Minimum);
   
    /// <summary>Variance.</summary>
    public T Variance => T.CreateChecked(0.15) * _width * _width;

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

    /// <inheritdoc />
    public override T Median => Mean;
    
    /// <summary>Gets the third standardized moment.</summary>
    public T Skewness => T.Zero;

    /// <summary>Gets the excess kurtosis.</summary>
    public T ExcessKurtosis => -T.CreateChecked(38) / T.CreateChecked(21);

    /// <summary>Gets the kurtosis.</summary>
    public T Kurtosis => ExcessKurtosis + Numbers<T>.Three;

    /// <summary>Gets the univariate moment characteristics.</summary>
    public UnivariateMoments<T> Moments => new(Mean, Variance, Skewness, ExcessKurtosis);

    /// <summary>Gets the differential entropy.</summary>
    public T DifferentialEntropy => T.Log(_width) - T.Log(Numbers<T>.Three) + Numbers<T>.Two / Numbers<T>.Three;

    /// <summary>Gets both boundary modes.</summary>
    public IModalSet<T> ModalSet => new FiniteModalSet<T>(new[] { Minimum, Maximum });

    /// <summary>Indicates that the density is symmetric.</summary>
    public bool IsSymmetric => true;

    /// <summary>Determines whether an outcome is within the support.</summary>
    public bool Contains(T x)
        => Support.Contains(x);
    
    /// <inheritdoc />
    public override T ProbabilityDensity(T x) => T.Exp(LogProbabilityDensity(x));

    /// <inheritdoc />
    public override T LogProbabilityDensity(T x)
    {
        if (x < Minimum || x > Maximum) 
            return T.NegativeInfinity;
       
        var centered = (x - Minimum) / _width - Fractions<T>.Half;
       
        return T.Log(T.CreateChecked(12)) + Numbers<T>.Two * T.Log(T.Abs(centered)) - T.Log(_width);
    }

    private T LogTail(T distance)
    {
        var t = distance / _width;
        return T.Log(distance) - T.Log(_width) + T.Log(Numbers<T>.Three - Numbers<T>.Six * t + Numbers<T>.Four * t * t);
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
        
        return x > Mean ? LogMath.LogOneMinusExp(LogTail(Maximum - x)) : LogTail(x - Minimum);
    }

    /// <inheritdoc />
    public override T Quantile(T p)
    {
        ValidateProbability(p);
        if (p == T.Zero)
            return Minimum;
        
        if (p == T.One) 
            return Maximum;
        
        var centered = T.Cbrt(Numbers<T>.Two * p - T.One);
        
        // Rationalize the subtraction near the lower endpoint.
        var t = p < Fractions<T>.Half ? p / (T.One - centered + centered * centered) : (T.One + centered) / Numbers<T>.Two;
        
        return T.Clamp(T.FusedMultiplyAdd(_width, t, Minimum), Minimum, Maximum);
    }
    
    /// <inheritdoc />
    public T LogSurvivalFunction(T x)
        => x <= Minimum ? T.Zero : x >= Maximum ? T.NegativeInfinity : x < Mean ? LogMath.LogOneMinusExp(LogTail(x - Minimum)) : LogTail(Maximum - x);
   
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
}
