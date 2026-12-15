using System.Numerics;
using MathForge.Characteristics.Moments;
using MathForge.Intervals;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Integers;
using MathForge.Numerics.Logarithmic;

namespace MathForge.Functions.Binomial;

public sealed class BernoulliFunctions<T> where T : IFloatingPointIeee754<T>
{
    private static readonly T Half = Fractions<T>.Half;
    private static readonly T Two = Numbers<T>.Two;
    private static readonly T Six = Numbers<T>.Six;

    private readonly T _logP;
    private readonly T _logQ;
    private readonly T _logVariance;
    private readonly T _logStandardDeviation;

    public BernoulliFunctions(T probability)
    {
        MathArgumentException.ThrowIfNotProbability(probability);
       
        P = probability;
        Q = T.One - probability;

        _logP = T.Log(P);
        _logQ = T.LogP1(-P);

        _logVariance = _logP + _logQ;
        _logStandardDeviation = Half * _logVariance;

        StandardDeviation = T.Sqrt(P) * T.Sqrt(Q);

        Moments = CalculateMoments();
    }

    public T Probability => P;

    public T P { get; }

    public T Q { get; }

    public int Minimum => P == T.One ? 1 : 0;

    public int Maximum => P == T.Zero ? 0 : 1;

    public T Mean => P;

    public int Median => P > Half ? 1 : 0;

    public T StandardDeviation { get; }

    public T ShannonEntropy => CalculateShannonEntropy();

    public UnivariateMoments<T> Moments { get; }

    public bool IsDegenerate =>
        P == T.Zero || P == T.One;

    public bool IsSymmetric => P == Half;
    
    /// <summary>
    /// Calculates the cumulant of the specified order.
    /// </summary>
    [Pure]
    public T Cumulant(int order)
        => BernoulliCumulants.Calculate(P, order);

    #region Probability Functions

    public int Quantile(T p)
    {
        MathArgumentException.ThrowIfNotFinite(p);
        MathArgumentException.ThrowIfNotInRange(p, Interval.Normalized<T>());

        if (IsDegenerate || p == T.Zero)
            return Minimum;

        if (p == T.One)
            return Maximum;

        return p <= Q ? 0 : 1;
    }

    public T ProbabilityMass(int x)
    {
        return x switch
        {
            0 => Q,
            1 => P,
            _ => T.Zero
        };
    }

    public T LogProbabilityMass(int x)
    {
        return x switch
        {
            0 => _logQ,
            1 => _logP,
            _ => T.NegativeInfinity
        };
    }

    public T CumulativeDistribution(int x)
    {
        if (x < 0)
            return T.Zero;

        return x == 0 ? Q : T.One;
    }

    public T LogCumulativeDistribution(int x)
    {
        if (x < 0)
            return T.NegativeInfinity;

        return x == 0 ? _logQ : T.Zero;
    }

    #endregion

    #region Reliability

    public T SurvivalFunction(int x)
    {
        if (x < 0)
            return T.One;

        return x == 0 ? P : T.Zero;
    }

    public T LogSurvivalFunction(int x)
    {
        if (x < 0)
            return T.Zero;

        return x == 0
            ? _logP
            : T.NegativeInfinity;
    }

    public T HazardFunction(int x)
    {
        if (x < Minimum)
            return T.Zero;

        if (x > Maximum)
            return T.NaN;

        return x == 0 ? Q : T.One;
    }

    public T LogHazardFunction(int x)
    {
        if (x < Minimum)
            return T.NegativeInfinity;

        if (x > Maximum)
            return T.NaN;

        return x == 0 ? _logQ : T.Zero;
    }

    public T CumulativeHazardFunction(int x)
    {
        return -LogSurvivalFunction(x);
    }

    #endregion

    #region Moments

    public T RawMoment(int order)
    {
        MathArgumentException.ThrowIfNegative(order);

        // X^r = X for every positive integer r.

        return order == 0 ? T.One : P;
    }

    public T LogRawMoment(int order)
    {
        MathArgumentException.ThrowIfNegative(order);

        return order == 0 ? T.Zero : _logP;
    }

    public T CentralMoment(int order)
    {
        MathArgumentException.ThrowIfNegative(order);

        if (order == 0)
            return T.One;

        if (order == 1 || IsDegenerate)
            return T.Zero;

        switch (order)
        {
            case 2: return Moments.Variance;
            case 3: return Moments.Variance * (Q - P);
            case 4: return Moments.Variance * (P * P + Q * Q);
        }

        if (IsSymmetric)
        {
            return (order & 1) == 0
                ? IntegerPower.Calculate(Half, order)
                : T.Zero;
        }

        return CalculateLogMomentFactor(order).Scale(_logVariance).ToValue();
    }

    public T StandardizedMoment(int order)
    {
        MathArgumentException.ThrowIfNegative(order);

        if (order == 0)
            return T.One;

        if (IsDegenerate)
            return T.NaN;

        switch (order)
        {
            case 1: return T.Zero;
            case 2: return T.One;
            case 3: return Moments.Skewness;
            case 4: return Moments.Kurtosis;
        }

        if (IsSymmetric)
            return (order & 1) == 0 ? T.One : T.Zero;
        
        return CalculateLogMomentFactor(order).Scale(-T.CreateChecked(order - 2) * _logStandardDeviation).ToValue();
    }

    public T FactorialMoment(int order)
    {
        MathArgumentException.ThrowIfNegative(order);

        // E[(X)_0] = 1
        // E[(X)_1] = p
        // E[(X)_r] = 0 for r >= 2.

        return order switch
        {
            0 => T.One,
            1 => P,
            _ => T.Zero
        };
    }
    
    /// <summary>
    /// Calculates the logarithm of a falling factorial moment.
    /// </summary>
    [Pure]
    public T LogFactorialMoment(int order)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(order);

        return order switch
        {
            0 => T.Zero,
            1 => _logP,
            _ => T.NegativeInfinity
        };
    }
    
    private UnivariateMoments<T> CalculateMoments()
    {
        if (IsDegenerate)
            return UnivariateMoments<T>.Degenerate(P);

        var variance = P * Q;

        return new UnivariateMoments<T>(
            P,
            variance,
            (Q - P) / StandardDeviation,
            T.One / variance - Numbers<T>.Six);
    }

    [Pure]
    private SignedLog<T> CalculateLogMomentFactor(int order)
    {
        var exponent = T.CreateChecked(order - 1);

        var first = new SignedLog<T>(T.One, exponent * _logQ);
        var second = new SignedLog<T>((order & 1) == 0 ? T.One : -T.One, exponent * _logP);

        return first + second;
    }

    #endregion

    #region Entropy

    private T CalculateShannonEntropy()
    {
        if (IsDegenerate)
            return T.Zero;

        // H(X) = -p*log(p) - q*log(q).
        return -T.FusedMultiplyAdd(P, _logP, Q * _logQ);
    }

    #endregion

    #region Generating Functions

    public T MomentGeneratingFunction(T t)
        => T.Exp(LogMomentGeneratingFunction(t));

    public T LogMomentGeneratingFunction(T t)
    {
        if (T.IsNaN(t))
            return T.NaN;

        if (t == T.Zero || P == T.Zero)
            return T.Zero;

        if (P == T.One)
            return t;

        if (T.IsPositiveInfinity(t))
            return T.PositiveInfinity;

        if (T.IsNegativeInfinity(t))
            return _logQ;

        if (T.Abs(t) <= Half)
            return T.LogP1(P * T.ExpM1(t));
        
        return LogMath.LogAddExp(_logQ, _logP + t);
    }

    /// <summary>
    /// Calculates the cumulant generating function.
    /// </summary>
    [Pure]
    public T CumulantGeneratingFunction(T t)
        => LogMomentGeneratingFunction(t);
    
    public T ProbabilityGeneratingFunction(T z)
    {
        if (T.IsNaN(z))
            return T.NaN;

        if (z == T.One || P == T.Zero)
            return T.One;

        if (P == T.One)
            return z;

        if (z >= Half && z <= Two)
            return T.FusedMultiplyAdd(P, z - T.One, T.One);
        
        return T.FusedMultiplyAdd(P, z, Q);
    }
    
    /// <summary>
    /// Calculates the logarithmic probability generating function.
    /// </summary>
    [Pure]
    public T LogProbabilityGeneratingFunction(T z)
    {
        MathArgumentException.ThrowIfNotProbability(z);

        if (z == T.One || P == T.Zero)
            return T.Zero;

        if (z == T.Zero)
            return _logQ;

        if (P == T.One)
            return T.Log(z);

        return LogMath.LogAddExp(_logQ, _logP + T.Log(z));
    }

    #endregion
}