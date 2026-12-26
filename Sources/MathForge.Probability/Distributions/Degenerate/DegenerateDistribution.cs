using System.Numerics;
using MathForge.Abstractions;
using MathForge.Characteristics.Entropy;
using MathForge.Characteristics.GeneratingFunctions;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Modality.Sets;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Intervals;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Integers;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Degenerate;

/// <summary>Assigns probability one to a single finite value.</summary>
/// <typeparam name="T">Numeric type used to represent the distribution values.</typeparam>
[Categories("Distributions", "Univariate", "Discrete", "Degenerate", "Bounded")]
public sealed class DegenerateDistribution<T> : Distribution<T>, 
    IUnivariateDistribution<T, T>,
    IDiscreteDistribution<T, T>,
    IUnivariateMoments<T>,
    IRawMoments<T>,
    ICentralMoments<T>,
    IStandardizedMoments<T>,
    ICumulants<T>,
    IIntervalSupport<T>,
    IMode<T>,
    ISurvivalFunction<T>,
    ILogMomentGeneratingFunction<T>,
    IShannonEntropy<T>
    where T : IFloatingPointIeee754<T>
{
    /// <summary>Places all probability at the supplied constant, defaulting to one.</summary>
    public DegenerateDistribution() : this(T.One) { }

    /// <summary>Places all probability at the supplied constant, defaulting to one.</summary>
    /// <param name="constant">Outcome that occurs with probability one.</param>
    public DegenerateDistribution(T constant)
    {
        MathGuard.ThrowIfNotFinite(constant);
        
        Constant = constant;

        Support = Interval.Closed(constant, constant);
        ModalSet = new SingletonModalSet<T>(constant);
    }

    /// <summary>Gets the only outcome with positive probability.</summary>
    public T Constant { get; }

    #region Characteristics

    /// <summary>Gets the expected value of the random variable.</summary>
    public T Mean => Constant;

    /// <summary>Gets the quantile at cumulative probability one half.</summary>
    public T Median => Constant;

    /// <summary>Gets a location of maximum density or probability mass.</summary>
    public T Mode => Constant;

    /// <summary>Gets the expected squared deviation from the mean.</summary>
    public T Variance => T.Zero;

    /// <summary>Returns the square root of the variance.</summary>
    public T StandardDeviation => T.Zero;

    /// <summary>Gets the third standardized moment, undefined for zero variance.</summary>
    public T Skewness => T.NaN;

    /// <summary>Gets the fourth standardized moment minus three.</summary>
    public T ExcessKurtosis => T.NaN;

    /// <summary>Gets the fourth standardized moment.</summary>
    public T Kurtosis => T.NaN;

    /// <summary>Gets the Shannon entropy of the discrete outcomes.</summary>
    public T Entropy => T.Zero;

    /// <summary>Gets the lower bound of the represented set.</summary>
    public T Minimum => Constant;

    /// <summary>Gets the upper bound of the represented set.</summary>
    public T Maximum => Constant;

    /// <summary>Gets the interval of possible outcomes.</summary>
    public Interval<T> Support { get; }

    /// <summary>Gets the outcomes attaining the maximum density or probability mass.</summary>
    public IModalSet<T> ModalSet { get; }

    /// <summary>Gets the distribution's mean, variance and standardized shape statistics.</summary>
    public UnivariateMoments<T> Moments => UnivariateMoments<T>.Degenerate(Constant);

    /// <summary>Tests membership in the support of the distribution.</summary>
    public bool Contains(T value) => NumericUtils.AreEqual(value, Constant);

    #endregion

    #region Sampling

    /// <summary>Returns the constant outcome without consuming a random sample.</summary>
    /// <param name="random">Random stream from which to draw samples.</param>
    public override T Sample(IRandom random) => Constant;

    #endregion

    #region Probability Functions

    /// <summary>Returns the quantile corresponding to the supplied cumulative probability.</summary>
    /// <param name="p">Cumulative probability in the closed interval [0, 1].</param>
    public T Quantile(T p)
    {
        MathGuard.ThrowIfNotFinite(p);
        MathGuard.ThrowIfNotInRange(p, Interval.Normalized<T>());
        
        return Constant;
    }

    /// <summary>Returns the probability assigned to exactly the supplied outcome.</summary>
    /// <param name="x">Outcome at which to evaluate the distribution.</param>
    public T ProbabilityMass(T x)
    {
        if (T.IsNaN(x))
            return T.NaN;

        return NumericUtils.AreEqual(x, Constant) ? T.One : T.Zero;
    }

    /// <summary>Returns the natural logarithm of the point mass, or negative infinity for zero mass.</summary>
    /// <param name="x">Outcome at which to evaluate the distribution.</param>
    public T LogProbabilityMass(T x)
    {
        if (T.IsNaN(x))
            return T.NaN;

        return NumericUtils.AreEqual(x, Constant) ? T.Zero : T.NegativeInfinity;
    }

    /// <summary>Returns the probability of an outcome less than or equal to the argument.</summary>
    /// <param name="x">Outcome at which to evaluate the distribution.</param>
    public T CumulativeDistribution(T x)
    {
        if (T.IsNaN(x))
            return T.NaN;

        return NumericUtils.LessThan(x, Constant) ? T.Zero : T.One;
    }
    
    /// <summary>Returns the natural logarithm of the cumulative probability.</summary>
    /// <param name="x">Outcome at which to evaluate the distribution.</param>
    public T LogCumulativeDistribution(T x)
    {
        if (T.IsNaN(x))
            return T.NaN;

        return NumericUtils.LessThan(x, Constant) ? T.Zero : T.NegativeInfinity;
    }

    /// <summary>Returns the probability of an outcome strictly greater than the argument.</summary>
    /// <param name="x">Outcome at which to evaluate the distribution.</param>
    public T SurvivalFunction(T x)
    {
        if (T.IsNaN(x))
            return T.NaN;

        return NumericUtils.LessThan(x, Constant) ? T.One : T.Zero;
    }

    /// <summary>Returns the natural logarithm of the upper-tail probability.</summary>
    /// <param name="x">Outcome at which to evaluate the distribution.</param>
    public T LogSurvivalFunction(T x)
    {
        if (T.IsNaN(x))
            return T.NaN;

        return NumericUtils.LessThan(x, Constant) ? T.Zero : T.NegativeInfinity;
    }

    #endregion

    #region Moments

    /// <summary>Returns the expected value of the random variable raised to the requested power.</summary>
    /// <param name="order">Order of the requested statistic.</param>
    public T RawMoment(int order) 
        => IntegerPower.Calculate(Constant, order);

    /// <summary>Returns the expected power of the deviation from the mean for the requested order.</summary>
    /// <param name="order">Order of the requested statistic.</param>
    public T CentralMoment(int order)
    {
        MathGuard.ThrowIfNegative(order);
        return order == 0 ? T.One : T.Zero;
    }

    /// <summary>Returns the central moment divided by the standard deviation raised to the same order.</summary>
    /// <param name="order">Order of the requested statistic.</param>
    public T StandardizedMoment(int order)
    {
        MathGuard.ThrowIfNegative(order);
        return T.NaN;
    }

    /// <summary>Returns the cumulant of the specified order.</summary>
    /// <param name="order">Order of the requested statistic.</param>
    public T Cumulant(int order)
    {
        MathGuard.ThrowIfNegativeOrZero(order);
        return order == 1 ? Constant : T.Zero;
    }

    #endregion

    #region Generating Functions

    /// <summary>Evaluates the expectation of exp(tX) where it exists.</summary>
    /// <param name="t">Argument of the generating function.</param>
    public T MomentGeneratingFunction(T t)
        => T.Exp(LogMomentGeneratingFunction(t));

    /// <summary>Returns the logarithm of the moment generating function at the supplied argument.</summary>
    /// <param name="t">Argument of the generating function.</param>
    public T LogMomentGeneratingFunction(T t)
    {
        if (T.IsNaN(t))
            return T.NaN;

        if (NumericUtils.AreEqual(Constant, T.Zero))
            return T.Zero;

        return Constant * t;
    }

    #endregion

    #region Equality

    /// <summary>Returns a textual representation of the value.</summary>
    public override string ToString() 
        => $"Degenerate Distribution [Constant = {Constant}]";

    /// <summary>Tests whether the supplied value is equal to this instance.</summary>
    public override bool Equals(object? obj) 
        => obj is DegenerateDistribution<T> other && Constant.Equals(other.Constant);

    /// <summary>Computes a hash code consistent with value equality.</summary>
    public override int GetHashCode() 
        => HashCode.Combine(typeof(DegenerateDistribution<T>), Constant);

    #endregion
}