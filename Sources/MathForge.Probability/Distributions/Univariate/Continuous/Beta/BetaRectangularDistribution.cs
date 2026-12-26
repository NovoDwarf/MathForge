using System.Numerics;
using MathForge.Core.Attributes;
using MathForge.Characteristics.Quantiles;
using MathForge.Characteristics.Support;
using MathForge.Intervals;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Modality.Sets;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Numerical.RootFinding;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Distributions.Univariate.Continuous.Beta;

/// <summary>
/// Represents a mixture of a beta distribution and the uniform distribution on [0, 1].
/// </summary>
/// <typeparam name="T">The floating-point numeric type.</typeparam>
[Categories("Distributions", "Univariate", "Continuous", "Bounded")]
[UsedImplicitly]
public sealed class BetaRectangularDistribution<T> : ContinuousDistribution<T>, 
    IQuartiles<T>, 
    IUnivariateMoments<T>, 
    IIntervalSupport<T>,
    IRawMoments<T>, 
    IModalDistribution<T>, 
    IHazardFunction<T>
    where T : IFloatingPointIeee754<T>
{
    private readonly BetaDistribution<T> _beta;

    /// <summary>
    /// Creates the uniform special case.
    /// </summary>
    public BetaRectangularDistribution() : this(T.One, T.One, T.CreateChecked(0.5)) { }

    /// <summary>
    /// Creates a beta-rectangular mixture with the stated probability of choosing the beta component.
    /// </summary>
    public BetaRectangularDistribution(T alpha, T beta, T betaWeight)
    {
        MathGuard.ThrowIfNotProbability(betaWeight);
        _beta = new BetaDistribution<T>(alpha, beta);
        BetaWeight = betaWeight;
    }

    /// <summary>First beta shape.</summary>
    public T Alpha => _beta.Alpha;
   
    /// <summary>Second beta shape.</summary>
    public T Beta => _beta.Beta;
   
    /// <summary>Probability of choosing the beta component.</summary>
    public T BetaWeight { get; }
    
    /// <summary>Expected value.</summary>
    public T Mean => BetaWeight * _beta.Mean + T.CreateChecked(0.5) * (T.One - BetaWeight);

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

    /// <summary>Gets all modes of the mixture.</summary>
    public IModalSet<T> ModalSet => BetaWeight == T.Zero ? new IntervalModalSet<T>(Support) : _beta.ModalSet;

    /// <summary>Indicates whether the mixture is symmetric.</summary>
    public bool IsSymmetric => BetaWeight == T.Zero || Alpha == Beta;

    /// <summary>Gets the variance.</summary>
    public T Variance => BetaWeight == T.Zero ? T.One / T.CreateChecked(12) : BetaWeight == T.One ? _beta.Variance : BetaWeight * _beta.Variance + (T.One - BetaWeight) / T.CreateChecked(12) + BetaWeight * (T.One - BetaWeight) * T.Pow(_beta.Mean - T.CreateChecked(0.5), T.CreateChecked(2));

    /// <summary>Gets the standard deviation.</summary>
    public T StandardDeviation => T.Sqrt(Variance);

    private T CentralMoment3
    {
        get
        {
            if (BetaWeight == T.Zero) return T.Zero;
            if (BetaWeight == T.One) return _beta.CentralMoment(3);
            var betaOffset = _beta.Mean - Mean;
            var uniformOffset = T.CreateChecked(0.5) - Mean;
            var betaMoment = _beta.CentralMoment(3) + T.CreateChecked(3) * betaOffset * _beta.Variance + betaOffset * betaOffset * betaOffset;
            var uniformMoment = uniformOffset / T.CreateChecked(4) + uniformOffset * uniformOffset * uniformOffset;
            return BetaWeight * betaMoment + (T.One - BetaWeight) * uniformMoment;
        }
    }

    private T CentralMoment4
    {
        get
        {
            if (BetaWeight == T.Zero) 
                return T.One / T.CreateChecked(80);
         
            if (BetaWeight == T.One)
                return _beta.CentralMoment(4);
           
            var betaOffset = _beta.Mean - Mean;
            var uniformOffset = T.CreateChecked(0.5) - Mean;
            var betaSquare = betaOffset * betaOffset;
            var uniformSquare = uniformOffset * uniformOffset;
           
            var betaMoment = _beta.CentralMoment(4) + T.CreateChecked(4) * betaOffset * _beta.CentralMoment(3)
                + T.CreateChecked(6) * betaSquare * _beta.Variance + betaSquare * betaSquare;
           
            var uniformMoment = T.One / T.CreateChecked(80) + uniformSquare / T.CreateChecked(2) + uniformSquare * uniformSquare;
            return BetaWeight * betaMoment + (T.One - BetaWeight) * uniformMoment;
        }
    }

    /// <summary>Gets the standardized third moment.</summary>
    public T Skewness => BetaWeight == T.One ? _beta.Skewness : ((CentralMoment3 / StandardDeviation) / StandardDeviation) / StandardDeviation;
   
    /// <summary>Gets the excess kurtosis.</summary>
    public T ExcessKurtosis => BetaWeight == T.One ? _beta.ExcessKurtosis : (CentralMoment4 / Variance) / Variance - T.CreateChecked(3);
  
    /// <summary>Gets the kurtosis.</summary>
    public T Kurtosis => ExcessKurtosis + T.CreateChecked(3);
  
    /// <summary>Gets the univariate moment characteristics.</summary>
    public UnivariateMoments<T> Moments => new(Mean, Variance, Skewness, ExcessKurtosis);

    /// <summary>Determines whether an outcome is within the support.</summary>
    public bool Contains(T x) => Support.Contains(x);
    
    /// <inheritdoc />
    public override T ProbabilityDensity(T x) => T.Exp(LogProbabilityDensity(x));

    /// <inheritdoc />
    public override T LogProbabilityDensity(T x)
    {
        if (T.IsNaN(x)) 
            return T.NaN;
        
        if (x < T.Zero || x > T.One) 
            return T.NegativeInfinity;
       
        if (BetaWeight == T.Zero)
            return T.Zero;
       
        if (BetaWeight == T.One) 
            return _beta.LogProbabilityDensity(x);
       
        return LogMath.LogAddExp(T.Log(BetaWeight) + _beta.LogProbabilityDensity(x), T.LogP1(-BetaWeight));
    }

    /// <inheritdoc />
    public override T CumulativeDistribution(T x)
    {
        if (x <= T.Zero)
            return T.Zero;
       
        if (x >= T.One) 
            return T.One;
        
        return BetaWeight == T.Zero ? x : BetaWeight * _beta.CumulativeDistribution(x) + (T.One - BetaWeight) * x;
    }

    /// <inheritdoc />
    public override T Quantile(T p)
    {
        ValidateProbability(p);
        
        if (p == T.Zero || p == T.One || BetaWeight == T.Zero) 
            return p;
        
        if (BetaWeight == T.One)
            return _beta.Quantile(p);
       
        return Bisection.LowerBoundRepresentable(x => CumulativeDistribution(x) >= p, T.Zero, T.One);
    }

    /// <inheritdoc />
    public override T Sample(IRandom random)
    {
        MathGuard.ThrowIfNull(random);
        return random.NextFloatingPoint<T>() < BetaWeight ? _beta.Sample(random) : random.NextFloatingPoint<T>();
    }
    
    /// <inheritdoc />
    public T RawMoment(int order)
    {
        MathGuard.ThrowIfNegative(order);
       
        if (order == 0)
            return T.One;
       
        if (BetaWeight == T.Zero) 
            return T.One / (T.CreateChecked(order) + T.One);
       
        return BetaWeight * _beta.RawMoment(order) + (T.One - BetaWeight) / (T.CreateChecked(order) + T.One);
    }

    /// <inheritdoc />
    public override T LogCumulativeDistribution(T x)
        => x <= T.Zero ? T.NegativeInfinity : x >= T.One ? T.Zero : BetaWeight == T.Zero ? T.Log(x) : BetaWeight == T.One ? _beta.LogCumulativeDistribution(x) :
            LogMath.LogAddExp(T.Log(BetaWeight) + _beta.LogCumulativeDistribution(x), T.LogP1(-BetaWeight) + T.Log(x));

    /// <inheritdoc />
    public T LogSurvivalFunction(T x)
        => x <= T.Zero ? T.Zero : x >= T.One ? T.NegativeInfinity : BetaWeight == T.Zero ? T.LogP1(-x) : BetaWeight == T.One ? _beta.LogSurvivalFunction(x) : LogMath.LogAddExp(T.Log(BetaWeight) + _beta.LogSurvivalFunction(x), T.LogP1(-BetaWeight) + T.LogP1(-x));
   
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
}
