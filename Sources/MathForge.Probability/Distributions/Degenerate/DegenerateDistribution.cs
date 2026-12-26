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
    public DegenerateDistribution() : this(T.One) { }

    public DegenerateDistribution(T constant)
    {
        MathGuard.ThrowIfNotFinite(constant);
        
        Constant = constant;

        Support = Interval.Closed(constant, constant);
        ModalSet = new SingletonModalSet<T>(constant);
    }

    public T Constant { get; }

    #region Characteristics

    public T Mean => Constant;

    public T Median => Constant;

    public T Mode => Constant;

    public T Variance => T.Zero;

    public T StandardDeviation => T.Zero;

    public T Skewness => T.NaN;

    public T ExcessKurtosis => T.NaN;

    public T Kurtosis => T.NaN;

    public T Entropy => T.Zero;

    public T Minimum => Constant;

    public T Maximum => Constant;

    public Interval<T> Support { get; }

    public IModalSet<T> ModalSet { get; }

    public UnivariateMoments<T> Moments => UnivariateMoments<T>.Degenerate(Constant);

    public bool Contains(T value) => NumericUtils.AreEqual(value, Constant);

    #endregion

    #region Sampling

    public override T Sample(IRandom random) => Constant;

    #endregion

    #region Probability Functions

    public T Quantile(T p)
    {
        MathGuard.ThrowIfNotFinite(p);
        MathGuard.ThrowIfNotInRange(p, Interval.Normalized<T>());
        
        return Constant;
    }

    public T ProbabilityMass(T x)
    {
        if (T.IsNaN(x))
            return T.NaN;

        return NumericUtils.AreEqual(x, Constant) ? T.One : T.Zero;
    }

    public T LogProbabilityMass(T x)
    {
        if (T.IsNaN(x))
            return T.NaN;

        return NumericUtils.AreEqual(x, Constant) ? T.Zero : T.NegativeInfinity;
    }

    public T CumulativeDistribution(T x)
    {
        if (T.IsNaN(x))
            return T.NaN;

        return NumericUtils.LessThan(x, Constant) ? T.Zero : T.One;
    }
    
    public T LogCumulativeDistribution(T x)
    {
        if (T.IsNaN(x))
            return T.NaN;

        return NumericUtils.LessThan(x, Constant) ? T.Zero : T.NegativeInfinity;
    }

    public T SurvivalFunction(T x)
    {
        if (T.IsNaN(x))
            return T.NaN;

        return NumericUtils.LessThan(x, Constant) ? T.One : T.Zero;
    }

    public T LogSurvivalFunction(T x)
    {
        if (T.IsNaN(x))
            return T.NaN;

        return NumericUtils.LessThan(x, Constant) ? T.Zero : T.NegativeInfinity;
    }

    #endregion

    #region Moments

    public T RawMoment(int order)
    {
        return IntegerPower.Calculate(Constant, order);
    }

    public T CentralMoment(int order)
    {
        MathGuard.ThrowIfNegative(order);

        return order == 0 ? T.One : T.Zero;
    }

    public T StandardizedMoment(int order)
    {
        MathGuard.ThrowIfNegative(order);

        return T.NaN;
    }

    public T Cumulant(int order)
    {
        MathGuard.ThrowIfNegativeOrZero(order);

        return order == 1 ? Constant : T.Zero;
    }

    #endregion

    #region Generating Functions

    public T MomentGeneratingFunction(T t)
    {
        return T.Exp(LogMomentGeneratingFunction(t));
    }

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

    public override string ToString() 
        => $"Degenerate Distribution [Constant = {Constant}]";

    public override bool Equals(object? obj) 
        => obj is DegenerateDistribution<T> other && Constant.Equals(other.Constant);

    public override int GetHashCode() 
        => HashCode.Combine(typeof(DegenerateDistribution<T>), Constant);

    #endregion
}