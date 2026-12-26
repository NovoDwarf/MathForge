using System.Numerics;
using MathForge.Characteristics.Support;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Moments;
using MathForge.Numerics.Constants;
using MathForge.Core.Attributes;
using MathForge.Numerical.SpecialFunctions.Gamma;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;
using MathForge.Numerics.Summation;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.Poisson;

/// <summary>
/// Represents the Conway-Maxwell-Poisson distribution, with mass proportional to lambda^k / (k!)^nu.
/// </summary>
/// <typeparam name="TInteger">Integer outcome type.</typeparam>
/// <typeparam name="TReal">Floating-point representation.</typeparam>
/// <remarks>
/// At nu = 1 the law is Poisson; at nu = 0 and lambda &lt; 1 it is geometric on the nonnegative integers.
/// Otherwise normalization uses a mode-centered series. The series is truncated only when a geometric
/// bound on the remaining relative mass is below 1e-22; if more than one million terms or the exactly representable integer range of TReal are necessary
/// the constructor throws <see cref="ArithmeticException"/> rather than returning an unnormalized law.
/// Small upper tails are evaluated separately by descending log-mass recurrence; the same term and precision
/// limits apply to these evaluations.
/// </remarks>
[Categories("Distributions", "Univariate", "Discrete", "Infinite")]
public sealed class ConwayMaxwellPoissonDistribution<TInteger, TReal> : DiscreteDistribution<TInteger, TReal>, 
    ILowerBoundedSupport<TInteger>,
    ISupport<TInteger>, 
    ISurvivalFunction<TInteger, TReal>, 
    IUnivariateMoments<TReal>
    where TInteger : IBinaryInteger<TInteger>, IMinMaxValue<TInteger>
    where TReal : IFloatingPointIeee754<TReal>
{
    private const int MaximumTerms = 1_000_000;
    
    private static readonly TReal LogRelativeTolerance = TReal.CreateChecked(-50.65687204586901); // log(1e-22)
   
    private readonly TReal _logLambda;
  
    private readonly PoissonDistribution<TInteger, TReal>? _poisson;
   
    private readonly TReal[]? _logMasses;
    private readonly TReal[]? _logPrefix;
    private readonly TReal[]? _logTail;
    
    private readonly int _mode;
    
    private readonly TReal _logNormalization;

    /// <summary>
    /// Creates a Poisson distribution of mean one.
    /// </summary>
    public ConwayMaxwellPoissonDistribution() : this(TReal.One, TReal.One) { }

    /// <summary>
    /// Creates a Conway-Maxwell-Poisson distribution with the specified shape.
    /// </summary>
    /// <param name="lambda">Nonnegative intensity parameter.</param>
    /// <param name="nu">Nonnegative dispersion parameter. If zero, lambda must be less than one.</param>
    public ConwayMaxwellPoissonDistribution(TReal lambda, TReal nu)
    {
        MathGuard.ThrowIfNotNonNegativeFinite(lambda);
        MathGuard.ThrowIfNotNonNegativeFinite(nu);
       
        if (nu == TReal.Zero)
            MathGuard.ThrowIfGreaterThanOrEqual(lambda, TReal.One, nameof(lambda), "For nu = 0, lambda must be less than one.");

        Lambda = lambda;
        Nu = nu;
      
        _logLambda = TReal.Log(lambda);
       
        if (lambda == TReal.Zero)
        {
            Skewness = ExcessKurtosis = TReal.NaN;
            return;
        }

        if (nu == TReal.One)
        {
            _poisson = new PoissonDistribution<TInteger, TReal>(lambda);
            
            Mean = Variance = lambda;
            Skewness = _poisson.Skewness;
            ExcessKurtosis = _poisson.ExcessKurtosis;
            
            return;
        }

        if (nu == TReal.Zero)
        {
            var complement = TReal.One - lambda;
           
            Mean = lambda / complement;
            Variance = Mean / complement;
            Skewness = (TReal.One + lambda) / TReal.Sqrt(lambda);
            ExcessKurtosis = TReal.One / lambda + lambda + Numbers<TReal>.Four;
            
            return;
        }

        var mode = TReal.Exp(_logLambda / nu);
        
        MathGuard.ThrowIfGreaterThanOrEqual(mode, TReal.Min(TReal.CreateSaturating(MaximumTerms), Floats<TReal>.MaxSafeInteger), MathGuardExceptionKind.Arithmetic, null, "The Conway-Maxwell-Poisson mode exceeds the supported normalization range.");
        
        _mode = int.CreateChecked(mode);
        
        var weights = new List<TReal>(new TReal[_mode + 1]);

        // Scale all terms relative to the mode to avoid a potentially enormous normalizing constant.
        for (var index = _mode; index > 0; index--)
            weights[index - 1] = weights[index] - LogRatio(index);

        var sum = new CompensatedSum<TReal>();
        
        foreach (var weight in weights)
            sum.Add(TReal.Exp(weight));

        while (true)
        {
            var nextRatio = LogRatio(weights.Count);
            var logNext = weights[^1] + nextRatio;
            
            if (nextRatio < TReal.Zero && logNext - TReal.Log(-TReal.ExpM1(nextRatio)) <= TReal.Log(sum.Value) + LogRelativeTolerance)
                break;

            if (weights.Count == MaximumTerms || TReal.CreateSaturating(weights.Count) >= Floats<TReal>.MaxSafeInteger)
                throw new ArithmeticException("The Conway-Maxwell-Poisson normalization series did not converge within its term limit.");

            weights.Add(logNext);
            sum.Add(TReal.Exp(logNext));
        }

        _logNormalization = TReal.Log(sum.Value);
        _logMasses = weights.ToArray();
        _logPrefix = new TReal[_logMasses.Length];
        _logTail = new TReal[_logMasses.Length];
        
        var firstMoment = new CompensatedSum<TReal>();
        var prefix = TReal.NegativeInfinity;
       
        for (var index = 0; index < _logMasses.Length; index++)
        {
            _logMasses[index] -= _logNormalization;
            
            var probability = TReal.Exp(_logMasses[index]);
           
            firstMoment.Add(TReal.CreateChecked(index) * probability);
            prefix = LogMath.LogAddExp(prefix, _logMasses[index]);
           
            _logPrefix[index] = TReal.Min(TReal.Zero, prefix);
        }

        Mean = firstMoment.Value;
       
        var secondMoment = new CompensatedSum<TReal>();
        var thirdMoment = new CompensatedSum<TReal>();
        var fourthMoment = new CompensatedSum<TReal>();
        var tail = TReal.NegativeInfinity;
       
        for (var index = _logMasses.Length - 1; index >= 0; index--)
        {
            var delta = TReal.CreateChecked(index) - Mean;
            var centeredWeight = delta * delta * TReal.Exp(_logMasses[index]);
           
            secondMoment.Add(centeredWeight);
            thirdMoment.Add(centeredWeight * delta);
            fourthMoment.Add(centeredWeight * delta * delta);
            
            _logTail[index] = TReal.Min(TReal.Zero, tail);
           
            tail = LogMath.LogAddExp(tail, _logMasses[index]);
        }
        
        Variance = secondMoment.Value;
       
        var deviation = TReal.Sqrt(Variance);
       
        Skewness = Variance == TReal.Zero ? TReal.NaN : thirdMoment.Value / Variance / deviation;
        ExcessKurtosis = Variance == TReal.Zero ? TReal.NaN : fourthMoment.Value / Variance / Variance - Numbers<TReal>.Three;
    }

    /// <summary>Intensity parameter.</summary>
    public TReal Lambda { get; }

    /// <summary>Dispersion parameter.</summary>
    public TReal Nu { get; }

    /// <summary>Expected count.</summary>
    public TReal Mean { get; }

    /// <summary>Population variance of the count.</summary>
    public TReal Variance { get; }

    /// <inheritdoc />
    public TReal StandardDeviation => TReal.Sqrt(Variance);

    /// <inheritdoc />
    public TReal Skewness { get; }

    /// <inheritdoc />
    public TReal ExcessKurtosis { get; }

    /// <inheritdoc />
    public TInteger Minimum => TInteger.Zero;

    /// <inheritdoc />
    public bool Contains(TInteger value) 
        => value >= TInteger.Zero && (Lambda > TReal.Zero || value == TInteger.Zero);

    /// <inheritdoc />
    public override TReal ProbabilityMass(TInteger x) => TReal.Exp(LogProbabilityMass(x));

    /// <inheritdoc />
    public override TReal LogProbabilityMass(TInteger x)
    {
        if (x < TInteger.Zero)
            return TReal.NegativeInfinity;
        
        if (Lambda == TReal.Zero)
            return x == TInteger.Zero ? TReal.Zero : TReal.NegativeInfinity;
       
        if (_poisson is not null)
            return _poisson.LogProbabilityMass(x);
       
        if (Nu == TReal.Zero)
            return TReal.LogP1(-Lambda) + TReal.CreateSaturating(x) * _logLambda;
       
        if (int.CreateSaturating(x) < _logMasses!.Length)
            return _logMasses[int.CreateChecked(x)];

        // Outside the normalization table the omitted mass is negligible, but its log mass
        // is still evaluable. The reference weight at the mode is one.
        if (!TReal.IsFinite(TReal.CreateSaturating(x)))
            return TReal.NegativeInfinity;
       
        return (TReal.CreateSaturating(x) - TReal.CreateChecked(_mode)) * _logLambda
            - Nu * (LogGammaFunction.Calculate(TReal.CreateSaturating(x) + TReal.One) - LogGammaFunction.Calculate(TReal.CreateChecked(_mode + 1)))
            - _logNormalization;
    }

    /// <inheritdoc />
    public override TReal CumulativeDistribution(TInteger x)
    {
        if (x < TInteger.Zero)
            return TReal.Zero;
      
        if (Lambda == TReal.Zero)
            return TReal.One;
        
        if (_poisson is not null)
            return _poisson.CumulativeDistribution(x);
        
        if (Nu == TReal.Zero)
            return -TReal.ExpM1((TReal.CreateSaturating(x) + TReal.One) * _logLambda);
       
        if (int.CreateSaturating(x) >= _logPrefix!.Length)
            return TReal.One;

        var index = int.CreateChecked(x);
        
        return _logPrefix[index] < -TReal.Log(TReal.One + TReal.One)
            ? TReal.Exp(_logPrefix[index])
            : -TReal.ExpM1(_logTail![index]);
    }

    /// <inheritdoc />
    public override TReal LogCumulativeDistribution(TInteger x)
    {
        if (x < TInteger.Zero)
            return TReal.NegativeInfinity;
       
        if (Lambda == TReal.Zero)
            return TReal.Zero;
       
        if (_poisson is not null)
            return _poisson.LogCumulativeDistribution(x);
       
        if (Nu == TReal.Zero)
            return LogMath.LogOneMinusExp((TReal.CreateSaturating(x) + TReal.One) * _logLambda);

        if (int.CreateSaturating(x) >= _logPrefix!.Length)
            return LogMath.LogOneMinusExp(LogSurvivalFunction(x));
       
        var index = int.CreateChecked(x);
        
        if (_logPrefix[index] < -TReal.Log(TReal.One + TReal.One))
            return _logPrefix[index];

        return LogMath.LogOneMinusExp(LogSurvivalFunction(x));
    }

    /// <inheritdoc />
    public override TInteger Quantile(TReal p)
    {
        ValidateProbability(p);
        
        if (Lambda == TReal.Zero || p == TReal.Zero)
            return TInteger.Zero;
        
        if (_poisson is not null)
            return _poisson.Quantile(p);
        
        MathGuard.ThrowIfEquals(p, TReal.One, MathGuardExceptionKind.Overflow, null, "The quantile at probability one is infinite.");

        var high = _logMasses is null ? TInteger.One : TInteger.CreateSaturating(_logMasses.Length - 1);
       
        while (!ReachesProbability(high))
        {
            if (high == TInteger.MaxValue)
                throw new OverflowException("The quantile is outside the representable range.");
          
            high = high > TInteger.MaxValue / (TInteger.One + TInteger.One) ? TInteger.MaxValue : high + high;
        }

        var low = TInteger.Zero;
       
        while (low < high)
        {
            var middle = low + (high - low) / (TInteger.One + TInteger.One);
            
            if (ReachesProbability(middle))
                high = middle;
            else
                low = middle + TInteger.One;
        }
        
        return low;

        bool ReachesProbability(TInteger value) => p <= TReal.One / (TReal.One + TReal.One)
            ? CumulativeDistribution(value) >= p
            : LogSurvivalFunction(value) <= TReal.LogP1(-p);
    }

    /// <inheritdoc />
    public override TInteger Sample(IRandom random)
    {
        MathGuard.ThrowIfNull(random);
        return _poisson is null ? base.Sample(random) : _poisson.Sample(random);
    }
    
    /// <inheritdoc />
    public TReal SurvivalFunction(TInteger x) => TReal.Exp(LogSurvivalFunction(x));

    /// <inheritdoc />
    public TReal LogSurvivalFunction(TInteger x)
    {
        if (x < TInteger.Zero)
            return TReal.Zero;
        
        if (Lambda == TReal.Zero)
            return TReal.NegativeInfinity;
       
        if (_poisson is not null)
            return _poisson.LogSurvivalFunction(x);
       
        if (Nu == TReal.Zero)
            return (TReal.CreateSaturating(x) + TReal.One) * _logLambda;

        if (int.CreateSaturating(x) < _logTail!.Length)
        {
            var cached = _logTail[int.CreateChecked(x)];
            
            // The normalization table omits at most 1e-22 relative mass. Use its
            // suffix only while that omitted contribution is below machine precision
            // relative to the suffix itself. Small upper tails need their own series.
            if (cached >= LogRelativeTolerance - TReal.Log(Floats<TReal>.MachineEpsilon))
                return cached;
        }

        var count = TReal.CreateSaturating(x);
        
        MathGuard.ThrowIfGreaterThanOrEqual(count, Floats<TReal>.MaxSafeInteger, MathGuardExceptionKind.Arithmetic, null, "The tail index exceeds the consecutive-integer range of the probability type.");
        
        return CalculateLogTail(count, LogProbabilityMass(x));
    }

    private TReal CalculateLogTail(TReal index, TReal logMass)
    {
        MathGuard.ThrowIfNotFinite(logMass, MathGuardExceptionKind.Arithmetic, null, "The logarithmic count probability is not representable.");
        
        var logSum = TReal.NegativeInfinity;

        for (var term = 0; term < MaximumTerms; term++)
        {
            var next = index + TReal.One;
            MathGuard.ThrowIfEquals(next, index, MathGuardExceptionKind.Arithmetic, null, "The tail index cannot advance at the selected precision.");

            var logRatio = _logLambda - Nu * TReal.Log(next);
            var logNext = logMass + logRatio;

            // Ratios decrease for positive nu. Bound the total remaining mass
            // by the first omitted term divided by one minus its ratio.
            if (logRatio < TReal.Zero && !TReal.IsNegativeInfinity(logSum) && logNext - TReal.Log(-TReal.ExpM1(logRatio)) <= logSum + LogRelativeTolerance)
                return TReal.Min(TReal.Zero, logSum);

            MathGuard.ThrowIfNotFinite(logNext, MathGuardExceptionKind.Arithmetic, null, "The logarithmic tail probability is not representable.");
           
            logSum = LogMath.LogAddExp(logSum, logNext);
            logMass = logNext;
            index = next;
        }

        throw new ArithmeticException("The Conway-Maxwell-Poisson tail series did not converge within its term limit.");
    }
    
    private TReal LogRatio(int k) => _logLambda - Nu * TReal.Log(TReal.CreateChecked(k));
}
