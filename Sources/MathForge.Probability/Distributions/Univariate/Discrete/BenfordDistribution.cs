using System.Numerics;
using MathForge.Characteristics.Entropy;
using MathForge.Characteristics.GeneratingFunctions;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Modality.Sets;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Functions;
using MathForge.Functions.Beta;
using MathForge.Intervals;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Sampling.Discrete;

namespace MathForge.Distributions.Univariate.Discrete;

[Categories("Distributions", "Univariate", "Discrete", "Finite")]
public sealed partial class BenfordDistribution<TInteger, TReal>
    : DiscreteDistribution<TInteger, TReal>,
      IUnivariateMoments<TReal>,
      IRawMoments<TReal>,
      ICentralMoments<TReal>,
      IStandardizedMoments<TReal>,
      IFactorialMoments<TReal>,
      IDiscreteIntervalSupport<TInteger>,
      IModalDistribution<TInteger>,
      IDiscreteHazardFunction<TInteger, TReal>,
      IShannonEntropy<TReal>,
      ILogMomentGeneratingFunction<TReal>,
      IProbabilityGeneratingFunction<TReal>,
      ICumulants<TReal>
    where TInteger : IBinaryInteger<TInteger>
    where TReal : IFloatingPointIeee754<TReal>
{
    private static readonly IModalSet<TInteger> OneModalSet = new SingletonModalSet<TInteger>(TInteger.One);

    private readonly BenfordDistributionFunctions _functions;

    public BenfordDistribution() : this(10) { }

    public BenfordDistribution(int radix)
    {
        MathArgumentException.ThrowIfLessThan(radix, 2);

        _functions = new BenfordDistributionFunctions(radix);
        
        Radix = radix;
        Maximum = TInteger.CreateChecked(radix - 1);
        Moments = _functions.Moments.ConvertTo<TReal>();
        Support = DiscreteInterval.Closed(Minimum, Maximum);
    }

    public int Radix { get; }

    public bool IsDegenerate => Radix == 2;

    #region Characteristics

    public TInteger Minimum => TInteger.One;

    public TInteger Maximum { get; }

    public TInteger Mode => TInteger.One;

    public TReal Mean => Moments.Mean;

    public TReal Variance => Moments.Variance;

    public TReal StandardDeviation => TReal.CreateSaturating(_functions.StandardDeviation);

    public TReal Skewness => Moments.Skewness;

    public TReal ExcessKurtosis => Moments.ExcessKurtosis;

    public TReal Kurtosis => Moments.Kurtosis;

    public TReal Entropy => TReal.CreateSaturating(_functions.ShannonEntropy);

    public UnivariateMoments<TReal> Moments { get; }

    public DiscreteInterval<TInteger> Support { get; }

    public IModalSet<TInteger> ModalSet => OneModalSet;

    public bool Contains(TInteger value) => Support.Contains(value);

    #endregion

    #region Sampling

    public override TInteger Sample(IRandom random)
    {
        ArgumentNullException.ThrowIfNull(random);

        if (IsDegenerate)
            return TInteger.One;

        return BenfordSampler.Sample<TInteger>(random, Radix);
    }

    #endregion

    #region Probability Functions

    public override TInteger Quantile(TReal p)
    {
        ValidateProbability(p);

        if (p == TReal.Zero || IsDegenerate)
            return Minimum;

        if (p == TReal.One)
            return Maximum;

        return TInteger.CreateChecked(_functions.Quantile(double.CreateChecked(p)));
    }

    public override TReal ProbabilityMass(TInteger x)
    {
        if (!Contains(x))
            return TReal.Zero;

        return TReal.CreateSaturating(_functions.ProbabilityMass(int.CreateChecked(x)));
    }

    public override TReal LogProbabilityMass(TInteger x)
    {
        if (!Contains(x))
            return TReal.NegativeInfinity;

        return TReal.CreateSaturating(_functions.LogProbabilityMass(int.CreateChecked(x)));
    }

    public override TReal CumulativeDistribution(TInteger x)
    {
        if (x < Minimum)
            return TReal.Zero;

        if (x >= Maximum)
            return TReal.One;

        return TReal.CreateSaturating(_functions.CumulativeDistribution(int.CreateChecked(x)));
    }

    public TReal LogCumulativeDistribution(TInteger x)
    {
        if (x < Minimum)
            return TReal.NegativeInfinity;

        if (x >= Maximum)
            return TReal.Zero;

        return TReal.CreateSaturating(_functions.LogCumulativeDistribution(int.CreateChecked(x)));
    }

    #endregion

    #region Reliability

    public TReal SurvivalFunction(TInteger x)
    {
        if (x < Minimum)
            return TReal.One;

        if (x >= Maximum)
            return TReal.Zero;

        return TReal.CreateSaturating(_functions.SurvivalFunction(int.CreateChecked(x)));
    }

    public TReal LogSurvivalFunction(TInteger x)
    {
        if (x < Minimum)
            return TReal.Zero;

        if (x >= Maximum)
            return TReal.NegativeInfinity;

        return TReal.CreateSaturating(_functions.LogSurvivalFunction(int.CreateChecked(x)));
    }

    public TReal HazardFunction(TInteger x)
    {
        if (x < Minimum)
            return TReal.Zero;

        if (x > Maximum)
            return TReal.NaN;

        return TReal.CreateSaturating(_functions.HazardFunction(int.CreateChecked(x)));
    }

    public TReal LogHazardFunction(TInteger x)
    {
        if (x < Minimum)
            return TReal.NegativeInfinity;

        if (x > Maximum)
            return TReal.NaN;

        return TReal.CreateSaturating(_functions.LogHazardFunction(int.CreateChecked(x)));
    }

    public TReal CumulativeHazardFunction(TInteger x)
    {
        return -LogSurvivalFunction(x);
    }

    #endregion

    #region Moments

    public TReal RawMoment(int order)
    {
        return TReal.CreateSaturating(_functions.RawMoment(order));
    }

    public TReal CentralMoment(int order)
    {
        return TReal.CreateSaturating(_functions.CentralMoment(order));
    }

    public TReal StandardizedMoment(int order)
    {
        return TReal.CreateSaturating(_functions.StandardizedMoment(order));
    }

    public TReal FactorialMoment(int order)
    {
        return TReal.CreateSaturating(_functions.FactorialMoment(order));
    }

    public TReal Cumulant(int order)
    {
        return TReal.CreateSaturating(_functions.Cumulant(order));
    }

    #endregion

    #region Generating Functions

    public TReal MomentGeneratingFunction(TReal t)
    {
        return TReal.CreateSaturating(_functions.MomentGeneratingFunction(double.CreateChecked(t)));
    }

    public TReal LogMomentGeneratingFunction(TReal t)
    {
        return TReal.CreateSaturating(_functions.LogMomentGeneratingFunction(double.CreateChecked(t)));
    }

    public TReal ProbabilityGeneratingFunction(TReal z)
    {
        return TReal.CreateSaturating(_functions.ProbabilityGeneratingFunction(double.CreateChecked(z)));
    }

    #endregion

    #region Equality

    public override string ToString()
    {
        return $"Benford Distribution [Radix = {Radix}]";
    }

    public override bool Equals(object? obj)
    {
        return obj is BenfordDistribution<TInteger, TReal> other && Radix == other.Radix;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(typeof(BenfordDistribution<TInteger, TReal>), Radix);
    }

    #endregion
}