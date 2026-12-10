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
using MathForge.Functions.Binomial;
using MathForge.Intervals;
using MathForge.LinearAlgebra.Vectors;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Sampling.Discrete;

namespace MathForge.Distributions.Univariate.Discrete;

[Categories("Distributions", "Univariate", "Discrete", "Finite")]
public sealed partial class BernoulliDistribution<TInteger, TReal>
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
    private static readonly TReal Half = Numbers<TReal>.Half;

    private static readonly IModalSet<TInteger> ZeroModalSet = new SingletonModalSet<TInteger>(TInteger.Zero);
    private static readonly IModalSet<TInteger> OneModalSet = new SingletonModalSet<TInteger>(TInteger.One);
    private static readonly IModalSet<TInteger> BothModalSet = new FiniteModalSet<TInteger>([TInteger.Zero, TInteger.One]);

    private readonly BernoulliFunctions<TReal> _functions;

    public BernoulliDistribution() : this(Half) { }

    public BernoulliDistribution(TReal probability)
    {
        MathArgumentException.ThrowIfNotFinite(probability);
        MathArgumentException.ThrowIfNotInRange(probability, Interval<TReal>.Normalized);

        Probability = probability;

        _functions = new BernoulliFunctions<TReal>(probability);

        Support = DiscreteInterval.Closed(Minimum, Maximum);
        ModalSet = CalculateModalSet();
    }

    public TReal Probability { get; }

    public TReal P => Probability;

    public TReal Q => _functions.Q;

    public bool IsDegenerate => _functions.IsDegenerate;

    public bool IsSymmetric => _functions.IsSymmetric;

    #region Characteristics

    public TInteger Minimum => P == TReal.One ? TInteger.One : TInteger.Zero;

    public TInteger Maximum => P == TReal.Zero ? TInteger.Zero : TInteger.One;

    public TReal Mean => P;

    public override TInteger Median => P > Half ? TInteger.One : TInteger.Zero;

    public TReal Variance => _functions.Moments.Variance;

    public TReal StandardDeviation => _functions.StandardDeviation;

    public TReal Skewness => _functions.Moments.Skewness;

    public TReal ExcessKurtosis => _functions.Moments.ExcessKurtosis;

    public TReal Kurtosis => _functions.Moments.Kurtosis;

    public TReal Entropy => _functions.ShannonEntropy;

    public UnivariateMoments<TReal> Moments => _functions.Moments;

    public DiscreteInterval<TInteger> Support { get; }

    public IModalSet<TInteger> ModalSet { get; }

    public bool Contains(TInteger value) => Support.Contains(value);

    #endregion

    #region Sampling

    public override TInteger Sample(IRandom random)
    {
        ArgumentNullException.ThrowIfNull(random);

        if (IsDegenerate)
            return Minimum;

        return BernoulliSampler.Sample<TInteger, TReal>(random, P);
    }

    public bool SampleBoolean(IRandom random)
    {
        ArgumentNullException.ThrowIfNull(random);

        if (IsDegenerate)
            return P == TReal.One;

        return BernoulliSampler.Sample(random, P);
    }

    #endregion

    #region Probability Functions

    public override TInteger Quantile(TReal p)
    {
        ValidateProbability(p);

        if (IsDegenerate || p == TReal.Zero)
            return Minimum;

        if (p == TReal.One)
            return Maximum;

        return p <= Q
            ? TInteger.Zero
            : TInteger.One;
    }

    public override TReal ProbabilityMass(TInteger x)
    {
        if (!Contains(x))
            return TReal.Zero;

        return _functions.ProbabilityMass(int.CreateChecked(x));
    }

    public override TReal LogProbabilityMass(TInteger x)
    {
        if (!Contains(x))
            return TReal.NegativeInfinity;

        return _functions.LogProbabilityMass(int.CreateChecked(x));
    }

    public override TReal CumulativeDistribution(TInteger x)
    {
        if (x < Minimum)
            return TReal.Zero;

        if (x >= Maximum)
            return TReal.One;

        return _functions.CumulativeDistribution(int.CreateChecked(x));
    }

    public TReal LogCumulativeDistribution(TInteger x)
    {
        if (x < Minimum)
            return TReal.NegativeInfinity;

        if (x >= Maximum)
            return TReal.Zero;

        return _functions.LogCumulativeDistribution(int.CreateChecked(x));
    }

    #endregion

    #region Reliability

    public TReal SurvivalFunction(TInteger x)
    {
        if (x < Minimum)
            return TReal.One;

        if (x >= Maximum)
            return TReal.Zero;

        return _functions.SurvivalFunction(int.CreateChecked(x));
    }

    public TReal LogSurvivalFunction(TInteger x)
    {
        if (x < Minimum)
            return TReal.Zero;

        if (x >= Maximum)
            return TReal.NegativeInfinity;

        return _functions.LogSurvivalFunction(int.CreateChecked(x));
    }

    public TReal HazardFunction(TInteger x)
    {
        if (x < Minimum)
            return TReal.Zero;

        if (x > Maximum)
            return TReal.NaN;

        return _functions.HazardFunction(int.CreateChecked(x));
    }

    public TReal LogHazardFunction(TInteger x)
    {
        if (x < Minimum)
            return TReal.NegativeInfinity;

        if (x > Maximum)
            return TReal.NaN;

        return _functions.LogHazardFunction(int.CreateChecked(x));
    }

    public TReal CumulativeHazardFunction(TInteger x)
    {
        return -LogSurvivalFunction(x);
    }

    #endregion

    #region Moments

    public TReal RawMoment(int order)
    {
        return _functions.RawMoment(order);
    }

    public TReal CentralMoment(int order)
    {
        return _functions.CentralMoment(order);
    }

    public TReal StandardizedMoment(int order)
    {
        return _functions.StandardizedMoment(order);
    }

    public TReal FactorialMoment(int order)
    {
        return _functions.FactorialMoment(order);
    }

    public TReal Cumulant(int order)
    {
        return _functions.Cumulant(order);
    }

    #endregion

    #region Generating Functions

    public TReal MomentGeneratingFunction(TReal t)
    {
        return _functions.MomentGeneratingFunction(t);
    }

    public TReal LogMomentGeneratingFunction(TReal t)
    {
        return _functions.LogMomentGeneratingFunction(t);
    }

    public TReal ProbabilityGeneratingFunction(TReal z)
    {
        return _functions.ProbabilityGeneratingFunction(z);
    }

    #endregion

    #region Modality

    private IModalSet<TInteger> CalculateModalSet()
    {
        if (P < Half)
            return ZeroModalSet;

        if (P > Half)
            return OneModalSet;

        return BothModalSet;
    }

    #endregion

    #region Equality

    public override string ToString()
    {
        return $"Bernoulli Distribution [Probability = {Probability}]";
    }

    public override bool Equals(object? obj)
    {
        return obj is BernoulliDistribution<TInteger, TReal> other && Probability.Equals(other.Probability);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(typeof(BernoulliDistribution<TInteger, TReal>), Probability);
    }

    #endregion
}