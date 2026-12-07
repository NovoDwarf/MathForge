using System.Numerics;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Modality.Sets;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Functions;
using MathForge.Functions.Argus;
using MathForge.Intervals;
using MathForge.Numerics.Exceptions;

namespace MathForge.Distributions.Univariate.Continuous;

[Categories("Distributions", "Univariate", "Continuous", "Bounded")]
public sealed partial class ArgusDistribution<T>
    : ContinuousDistribution<T>,
      IUnivariateMoments<T>,
      IRawMoments<T>,
      ICentralMoments<T>,
      IStandardizedMoments<T>,
      IIntervalSupport<T>,
      IMode<T>,
      IHazardFunction<T>
    where T : IFloatingPointIeee754<T>
{
    private readonly ArgusFunctions _functions;
    private readonly UnivariateMoments<T> _moments;

    public ArgusDistribution() : this(T.One, T.One) { }

    public ArgusDistribution(T chi) : this(chi, T.One) { }

    public ArgusDistribution(T chi, T scale)
    {
        MathArgumentException.ThrowIfNotFinite(chi);
        MathArgumentException.ThrowIfNegative(chi);

        MathArgumentException.ThrowIfNotFinite(scale);
        MathArgumentException.ThrowIfNegativeOrZero(scale);

        Chi = chi;
        Scale = scale;

        _functions = new ArgusFunctions(double.CreateChecked(chi), double.CreateChecked(scale));
        _moments = _functions.CalculateMoments().ConvertTo<T>();

        StandardDeviation = T.CreateSaturating(_functions.StandardDeviation);
        Mode = T.CreateSaturating(_functions.Mode);
        Support = Interval.Closed(T.Zero, scale);
        ModalSet = new SingletonModalSet<T>(Mode);
    }

    public T Chi { get; }

    public T Scale { get; }

    public bool IsLimit => Chi == T.Zero;

    #region Characteristics

    public T Minimum => T.Zero;

    public T Maximum => Scale;

    public T Mean => _moments.Mean;

    public T Variance => _moments.Variance;

    public T StandardDeviation { get; }

    public T Skewness => _moments.Skewness;

    public T ExcessKurtosis => _moments.ExcessKurtosis;

    public T Kurtosis => _moments.Kurtosis;

    public T Mode { get; }

    public Interval<T> Support { get; }

    public IModalSet<T> ModalSet { get; }

    public UnivariateMoments<T> Moments => _moments;

    public bool Contains(T value) => Support.Contains(value);

    #endregion

    #region Probability Functions

    public override T ProbabilityDensity(T x)
    {
        return T.CreateSaturating(_functions.ProbabilityDensity(double.CreateChecked(x)));
    }

    public override T LogProbabilityDensity(T x)
    {
        return T.CreateSaturating(_functions.LogProbabilityDensity(double.CreateChecked(x)));
    }

    public override T CumulativeDistribution(T x)
    {
        return T.CreateSaturating(_functions.CumulativeDistribution(double.CreateChecked(x)));
    }

    public T LogCumulativeDistribution(T x)
    {
        return T.CreateSaturating(_functions.LogCumulativeDistribution(double.CreateChecked(x)));
    }

    public override T Quantile(T p)
    {
        ValidateProbability(p);

        return T.CreateSaturating(_functions.Quantile(double.CreateChecked(p)));
    }

    #endregion

    #region Reliability

    public T SurvivalFunction(T x)
    {
        return T.CreateSaturating(_functions.SurvivalFunction(double.CreateChecked(x)));
    }

    public T LogSurvivalFunction(T x)
    {
        return T.CreateSaturating(_functions.LogSurvivalFunction(double.CreateChecked(x)));
    }

    public T HazardFunction(T x)
    {
        return T.CreateSaturating(_functions.HazardFunction(double.CreateChecked(x)));
    }

    public T LogHazardFunction(T x)
    {
        return T.CreateSaturating(
            _functions.LogHazardFunction(
                double.CreateChecked(x)));
    }

    public T CumulativeHazardFunction(T x)
    {
        return -LogSurvivalFunction(x);
    }

    #endregion

    #region Moments

    public T RawMoment(int order)
    {
        return T.CreateSaturating(_functions.RawMoment(order));
    }

    public T CentralMoment(int order)
    {
        return T.CreateSaturating(_functions.CentralMoment(order));
    }

    public T StandardizedMoment(int order)
    {
        return T.CreateSaturating(_functions.StandardizedMoment(order));
    }

    #endregion

    #region Equality

    public override string ToString()
    {
        return $"Argus Distribution [Chi = {Chi}, Scale = {Scale}]";
    }

    public override bool Equals(object? obj)
    {
        return obj is ArgusDistribution<T> other && Chi.Equals(other.Chi) && Scale.Equals(other.Scale);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(typeof(ArgusDistribution<T>), Chi, Scale);
    }

    #endregion
}