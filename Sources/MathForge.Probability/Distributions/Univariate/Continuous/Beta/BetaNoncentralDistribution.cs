using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Numerics.Constants;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Intervals;
using MathForge.Distributions.Univariate.Discrete.Poisson;
using MathForge.Numerical.RootFinding;
using MathForge.Numerical.SpecialFunctions.Beta;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Continuous.Beta;

/// <summary>Represents the singly noncentral beta law on [0, 1], with noncentrality in the first shape.</summary>
/// <typeparam name="T">Floating-point representation.</typeparam>
/// <remarks>
/// The law is a mixture of Beta(Alpha + K, Beta) distributions, where K has a Poisson law with
/// mean Noncentrality / 2. Numerical series throw <see cref="ArithmeticException"/> if their
/// relative tail bound has not converged after 100,000 terms (or the exact integer limit of T).
/// </remarks>
[Categories("Distributions", "Univariate", "Continuous", "Bounded")]
[UsedImplicitly]
public sealed class BetaNoncentralDistribution<T> : ContinuousDistribution<T>,
    IIntervalSupport<T>,
    ISurvivalFunction<T>,
    IRawMoments<T>
    where T : IFloatingPointIeee754<T>
{
    private const int MaximumTerms = 100_000;
   
    private static readonly T LogRelativeTolerance = T.Log(Floats<T>.MachineEpsilon);
    private static readonly T Half = T.One / (T.One + T.One);
   
    private readonly T _poissonMean;
    private readonly BetaDistribution<T> _central;

    /// <summary>
    /// Creates the uniform distribution on the unit interval.
    /// </summary>
    public BetaNoncentralDistribution() : this(T.One, T.One, T.Zero) { }

    /// <summary>
    /// Creates a singly noncentral beta distribution.
    /// </summary>
    /// <param name="alpha">Positive first shape parameter.</param>
    /// <param name="beta">Positive second shape parameter.</param>
    /// <param name="noncentrality">Nonnegative noncentrality parameter of the first shape.</param>
    public BetaNoncentralDistribution(T alpha, T beta, T noncentrality)
    {
        MathGuard.ThrowIfNotPositiveFinite(alpha);
        MathGuard.ThrowIfNotPositiveFinite(beta);
        MathGuard.ThrowIfNotNonNegativeFinite(noncentrality);

        Alpha = alpha;
        Beta = beta;
        Noncentrality = noncentrality;
       
        _poissonMean = noncentrality * Half;
        _central = new BetaDistribution<T>(alpha, beta);
    }

    /// <summary>First shape parameter.</summary>
    public T Alpha { get; }

    /// <summary>Second shape parameter.</summary>
    public T Beta { get; }

    /// <summary>Noncentrality parameter.</summary>
    public T Noncentrality { get; }

    /// <summary>Lower support bound.</summary>
    public T Minimum => T.Zero;

    /// <summary>Upper support bound.</summary>
    public T Maximum => T.One;

    /// <inheritdoc />
    public Interval<T> Support => Interval.Closed(T.Zero, T.One);

    /// <inheritdoc />
    public bool Contains(T value) => value >= T.Zero && value <= T.One;

    /// <summary>Expected value of the distribution.</summary>
    public T Mean => RawMoment(1);

    /// <summary>Second central moment, evaluated from the Poisson mixture.</summary>
    public T Variance
    {
        get
        {
            if (_poissonMean == T.Zero)
                return _central.Variance;
            var mean = Mean;
            return T.Max(T.Zero, T.FusedMultiplyAdd(-mean, mean, RawMoment(2)));
        }
    }

    /// <inheritdoc />
    public T RawMoment(int order)
    {
        MathGuard.ThrowIfNegative(order);
        
        if (order == 0)
            return T.One;
        
        if (_poissonMean == T.Zero)
            return _central.RawMoment(order);

        var logMean = T.Log(_poissonMean);
        var logWeight = -_poissonMean;
        var sum = T.NegativeInfinity;
      
        for (var index = 0; index < MaximumTerms && T.CreateChecked(index) < Floats<T>.MaxSafeInteger; index++)
        {
            var shape = Alpha + T.CreateChecked(index);
            var component = T.Zero;
           
            for (var offset = 0; offset < order; offset++)
            {
                var logShape = T.Log(shape + T.CreateChecked(offset));
                component += logShape - LogMath.LogAddExp(logShape, T.Log(Beta));
            }

            sum = LogMath.LogAddExp(sum, logWeight + component);
            var logRatio = logMean - T.Log(T.CreateChecked(index + 1));
           
            // Each conditional moment is at most one.
            if (TailConverged(logWeight, sum, logRatio))
                return T.Exp(T.Min(T.Zero, sum));
           
            logWeight += logRatio;
        }

        throw new ArithmeticException("The noncentral beta moment series did not converge within its term limit.");
    }

    /// <inheritdoc />
    public override T Sample(IRandom random)
    {
        MathGuard.ThrowIfNull(random);
        
        if (_poissonMean == T.Zero)
            return _central.Sample(random);

        var count = PoissonSampler<T>.Sample<long>(random, _poissonMean);
       
        return BetaSampler<T>.Sample(random, Alpha + T.CreateChecked(count), Beta);
    }

    /// <inheritdoc />
    public override T ProbabilityDensity(T x) => T.Exp(LogProbabilityDensity(x));

    /// <inheritdoc />
    public override T LogProbabilityDensity(T x)
    {
        if (_poissonMean == T.Zero)
            return _central.LogProbabilityDensity(x);
        
        if (T.IsNaN(x))
            return T.NaN;
        
        if (x < T.Zero || x > T.One)
            return T.NegativeInfinity;
       
        if (x == T.Zero)
            return Alpha < T.One ? T.PositiveInfinity : Alpha > T.One ? T.NegativeInfinity : T.Log(Beta) - _poissonMean;
       
        if (x == T.One)
            return Beta < T.One ? T.PositiveInfinity : Beta > T.One ? T.NegativeInfinity : LogMath.LogAddExp(T.Log(Alpha), T.Log(_poissonMean));

        var logMean = T.Log(_poissonMean);
        var logX = T.Log(x);
        var term = -_poissonMean + _central.LogProbabilityDensity(x);
        var sum = term;

        // f_(a+k+1,b)(x) / f_(a+k,b)(x) = x * (a+b+k)/(a+k).
        // The successive term ratios decrease, giving a geometric bound on the remainder.
        for (var index = 0; index < MaximumTerms && T.CreateChecked(index) < Floats<T>.MaxSafeInteger; index++)
        {
            var shape = Alpha + T.CreateChecked(index);
            var logShape = T.Log(shape);
            var logShapeRatio = LogMath.LogAddExp(logShape, T.Log(Beta)) - logShape;
            var logRatio = logMean + logX + logShapeRatio - T.Log(T.CreateChecked(index + 1));
           
            if (TailConverged(term, sum, logRatio))
                return sum;

            term += logRatio;
            sum = LogMath.LogAddExp(sum, term);
        }

        throw new ArithmeticException("The noncentral beta density series did not converge within its term limit.");
    }

    /// <inheritdoc />
    public override T CumulativeDistribution(T x) => T.Exp(LogCumulativeDistribution(x));

    /// <inheritdoc />
    public override T LogCumulativeDistribution(T x)
    {
        if (_poissonMean == T.Zero)
            return _central.LogCumulativeDistribution(x);
        
        if (T.IsNaN(x))
            return T.NaN;
        
        if (x <= T.Zero)
            return T.NegativeInfinity;
      
        if (x >= T.One)
            return T.Zero;

        return LogMixtureProbability(x, false);
    }

    /// <summary>
    /// Returns the probability of an outcome greater than x.
    /// </summary>
    public T SurvivalFunction(T x)
        => T.Exp(LogSurvivalFunction(x));

    /// <summary>
    /// Returns the natural logarithm of the survival probability.
    /// </summary>
    public T LogSurvivalFunction(T x)
    {
        if (_poissonMean == T.Zero)
            return _central.LogSurvivalFunction(x);
        
        if (T.IsNaN(x))
            return T.NaN;
        
        if (x <= T.Zero)
            return T.Zero;
       
        if (x >= T.One)
            return T.NegativeInfinity;

        return LogMixtureProbability(x, true);
    }

    /// <inheritdoc />
    public override T Quantile(T p)
    {
        ValidateProbability(p);
       
        if (p == T.Zero || p == T.One)
            return p;
       
        if (_poissonMean == T.Zero)
            return _central.Quantile(p);

        return p <= Half
            ? Bisection.LowerBoundRepresentable(x => LogCumulativeDistribution(x) >= T.Log(p), T.Zero, T.One)
            : Bisection.LowerBoundRepresentable(x => LogSurvivalFunction(x) <= T.LogP1(-p), T.Zero, T.One);
    }

    private T LogMixtureProbability(T x, bool survival)
    {
        var logMean = T.Log(_poissonMean);
        var logWeight = -_poissonMean;
        var sum = T.NegativeInfinity;
       
        for (var index = 0; index < MaximumTerms && T.CreateChecked(index) < Floats<T>.MaxSafeInteger; index++)
        {
            var shape = Alpha + T.CreateChecked(index);
            var logComponent = survival
                ? RegularizedIncompleteBetaFunction.LogComplement(x, shape, Beta)
                : RegularizedIncompleteBetaFunction.LogCalculate(x, shape, Beta);
           
            var term = logWeight + logComponent;
            
            sum = LogMath.LogAddExp(sum, term);

            var logRatio = logMean - T.Log(T.CreateChecked(index + 1));
            
            // Lower beta tails decrease as the first shape increases; upper tails are bounded by one.
            if (TailConverged(survival ? logWeight : term, sum, logRatio))
                return T.Min(T.Zero, sum);

            logWeight += logRatio;
        }

        throw new ArithmeticException("The noncentral beta probability series did not converge within its term limit.");
    }

    private static bool TailConverged(T logTerm, T logSum, T logRatio)
    {
        if (!(logRatio < T.Zero) || T.IsNegativeInfinity(logSum))
            return false;

        var logTail = logTerm + logRatio - T.Log(-T.ExpM1(logRatio));
       
        return logTail <= logSum + LogRelativeTolerance;
    }
}
