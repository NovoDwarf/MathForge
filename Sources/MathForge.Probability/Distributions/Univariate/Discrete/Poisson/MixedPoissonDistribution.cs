using System.Numerics;
using MathForge.Abstractions;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Numerical.RootFinding;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;
using MathForge.Numerics.Tables;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Univariate.Discrete.Poisson;

/// <summary>
/// Finite mixture of Poisson laws: the rate is chosen from a discrete mixing distribution.
/// </summary>
/// <typeparam name="T">The floating-point type used in calculations.</typeparam>
/// <typeparam name="TInteger">The integer count type.</typeparam>
[Categories("Distributions", "Univariate", "Discrete", "Mixture")]
public sealed class MixedPoissonDistribution<TInteger, T> : IDiscreteUnivariateDistribution<TInteger, T>, ISupport<TInteger>, ISurvivalFunction<TInteger, T>
    where TInteger : IBinaryInteger<TInteger>
    where T : IFloatingPointIeee754<T>
{
    private readonly T[] _rates;
    private readonly CategoricalTable<T> _mixing;

    /// <summary>Creates a unit-rate Poisson law.</summary>
    public MixedPoissonDistribution() : this([T.One], [T.One]) { }

    /// <summary>Creates a mixture with finite nonnegative rates and corresponding relative probability weights.</summary>
    public MixedPoissonDistribution(T[] rates, T[] weights)
    {
        MathGuard.ThrowIfNull(rates);
        MathGuard.ThrowIfNullOrLengthMismatch(weights, rates.Length, nameof(weights));
        MathGuard.ThrowIfAnyNotNonNegativeFinite(rates);
        _rates = (T[])rates.Clone();
        _mixing = new CategoricalTable<T>(weights);
    }

    /// <summary>Gets the expected count.</summary>
    public T Mean
    {
        get
        {
            var result = T.Zero;
            for (var index = 0; index < _rates.Length; index++)
                result += _mixing.Probabilities[index] * _rates[index];
            return result;
        }
    }

    /// <summary>Gets the sum of the mean conditional count variance and variance of the mixing rates.</summary>
    public T Variance
    {
        get
        {
            var mean = Mean;
            var result = mean;
            for (var index = 0; index < _rates.Length; index++)
            {
                var weight = _mixing.Probabilities[index];
                if (T.IsZero(weight)) 
                    continue;
               
                var deviation = T.Sqrt(weight) * (_rates[index] - mean);
               
                result = T.FusedMultiplyAdd(deviation, deviation, result);
            }
            return result;
        }
    }

    /// <summary>Gets a copy of the possible rates.</summary>
    public T[] Rates => (T[])_rates.Clone();

    /// <summary>Gets a copy of the rate probabilities.</summary>
    public T[] Weights => _mixing.Probabilities.ToArray();

    /// <summary>
    /// Checks membership in the count support.
    /// </summary>
    public bool Contains(TInteger value) 
        => value >= TInteger.Zero && (TInteger.IsZero(value) || HasPositiveRate());
    
    /// <inheritdoc />
    public TInteger Sample(IRandom random) 
        => PoissonSampler<T>.Sample<TInteger>(random, _rates[_mixing.Sample(random)]);

    /// <inheritdoc />
    public T ProbabilityMass(TInteger x) 
        => T.Exp(LogProbabilityMass(x));

    /// <inheritdoc />
    public T LogProbabilityMass(TInteger x)
        => LogMixture(x, PoissonFunctions.LogProbabilityMass<T>);

    /// <inheritdoc />
    public T CumulativeDistribution(TInteger x) 
        => T.Exp(LogCumulativeDistribution(x));

    /// <inheritdoc />
    public T LogCumulativeDistribution(TInteger x) => LogMixture(x, PoissonFunctions.LogCumulativeDistribution<T>);

    /// <summary>
    /// Evaluates the logarithm of the probability of counts exceeding x.
    /// </summary>
    public T LogSurvivalFunction(TInteger x)
        => LogMixture(x, PoissonFunctions.LogSurvivalFunction<T>);
    
    /// <inheritdoc />
    public T SurvivalFunction(TInteger x) => T.Exp(LogSurvivalFunction(x));

    /// <inheritdoc />
    public TInteger Quantile(T p)
    {
        MathGuard.ThrowIfNotProbability(p);
       
        if (T.IsZero(p) || !HasPositiveRate()) 
            return TInteger.Zero;
        
        MathGuard.ThrowIfEquals(p, T.One, MathGuardExceptionKind.Overflow, null, "The quantile is infinite.");
      
        var upperTail = p > T.One / (T.One + T.One);
        var target = upperTail ? T.LogP1(-p) : T.Log(p);
       
        bool Reached(BigInteger value)
        {
            var realValue = T.CreateChecked(value);
            var result = LogMixtureCore(realValue, upperTail ? PoissonFunctions.LogSurvivalFunction<T> : PoissonFunctions.LogCumulativeDistribution<T>);
            return upperTail ? result <= target : result >= target;
        }

        if (Reached(BigInteger.Zero))
            return TInteger.Zero;
        
        var maximum = BigInteger.CreateChecked(Floats<T>.MaxSafeInteger);
        var (lower, upper) = ExponentialSearch.Bracket(Reached, BigInteger.One, maximum);
        
        return TInteger.CreateChecked(Bisection.LowerBound(Reached, lower, upper));
    }

    private bool HasPositiveRate()
    {
        for (var index = 0; index < _rates.Length; index++)
            if (_mixing.Probabilities[index] > T.Zero && _rates[index] > T.Zero)
                return true;
        
        return false;
    }

    private T LogMixture(TInteger x, Func<T, T, T> logProbability)
        => LogMixtureCore(T.CreateSaturating(x), logProbability);

    private T LogMixtureCore(T x, Func<T, T, T> logProbability)
    {
        var result = T.NegativeInfinity;
       
        for (var index = 0; index < _rates.Length; index++)
        {
            var weight = _mixing.Probabilities[index];
            
            if (T.IsZero(weight)) 
                continue;
           
            result = LogMath.LogAddExp(result, T.Log(weight) + logProbability(x, _rates[index]));
        }
        return T.Min(T.Zero, result);
    }
}
