using System.Numerics;
using MathForge.Characteristics.GeneratingFunctions;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Functions.Binomial;
using MathForge.Intervals;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;
using MathForge.Sampling.Discrete;
using MathForge.Sampling.Discrete.Binomial;

namespace MathForge.Distributions.Univariate.Discrete.Binomial;

[Categories("Distributions", "Univariate", "Discrete", "Finite")]
public sealed partial class BinomialDistribution<TInteger, TReal>
    : DiscreteDistribution<TInteger, TReal>,
        IUnivariateMoments<TReal>,
        IMultipleModes<TInteger>,
        IDiscreteIntervalSupport<TInteger>,
        IDiscreteHazardFunction<TInteger, TReal>,
        IProbabilityGeneratingFunction<TReal>,
        ICumulants<TReal>,
      IFactorialMoments<TReal>
    where TInteger : IBinaryInteger<TInteger>
    where TReal : IFloatingPointIeee754<TReal>
{
    private readonly int _n;
    private readonly double _p;
    private readonly double _q;

    public BinomialDistribution() : this(TInteger.CreateChecked(10), Fractions<TReal>.Half) { }

    public BinomialDistribution(TInteger trials, TReal probability)
    {
        MathArgumentException.ThrowIfLessThan(trials, TInteger.Zero);

        if (!TReal.IsFinite(probability) || probability < TReal.Zero || probability > TReal.One)
        {
            throw new ArgumentOutOfRangeException(nameof(probability));
        }

        Trials = trials;
        Probability = probability;

        _n = int.CreateChecked(trials);
        _p = double.CreateChecked(probability);
        _q = 1.0 - _p;

        Modes = Array.AsReadOnly(Array.ConvertAll(BinomialFunctions.GetModes(_n, _p), static x => TInteger.CreateChecked(x)));
    }

    public TInteger Trials { get; }

    public TReal Probability { get; }

    public TReal P => Probability;

    public TReal Q => TReal.One - P;

    public bool IsDegenerate => Trials == TInteger.Zero || P == TReal.Zero || P == TReal.One;

    public bool IsSymmetric => IsDegenerate || P == Fractions<TReal>.Half;

    public TInteger Minimum => P == TReal.One ? Trials : TInteger.Zero;

    public TInteger Maximum => P == TReal.Zero ? TInteger.Zero : Trials;

    public DiscreteInterval<TInteger> Support => DiscreteInterval.Closed(Minimum, Maximum);

    public bool Contains(TInteger value) => value >= Minimum && value <= Maximum;

    public TReal Mean => TReal.CreateSaturating(_n * _p);

    public TReal Variance => TReal.CreateSaturating(_n * _p * _q);

    public TReal StandardDeviation => TReal.CreateSaturating(Math.Sqrt(_n * _p * _q));

    public TReal Skewness => IsDegenerate ? TReal.NaN : TReal.CreateSaturating((_q - _p) / Math.Sqrt(_n * _p * _q));

    public TReal ExcessKurtosis => IsDegenerate ? TReal.NaN : TReal.CreateSaturating((1.0 - 6.0 * _p * _q) / (_n * _p * _q));

    public IReadOnlyList<TInteger> Modes { get; }

    public override TInteger Sample(IRandom random)
    {
        return TInteger.CreateChecked(BinomialSampler.Sample(random, _n, _p));
    }

    public override TInteger Quantile(TReal p)
    {
        ValidateProbability(p);

        return TInteger.CreateChecked(BinomialFunctions.Quantile(_n, _p, double.CreateChecked(p)));
    }

    public override TReal ProbabilityMass(TInteger x)
    {
        if (x < Minimum || x > Maximum)
            return TReal.Zero;

        return TReal.CreateSaturating(BinomialFunctions.ProbabilityMass(_n, int.CreateChecked(x), _p));
    }

    public override TReal LogProbabilityMass(TInteger x)
    {
        if (x < Minimum || x > Maximum)
            return TReal.NegativeInfinity;

        return TReal.CreateSaturating(BinomialFunctions.LogProbabilityMass(_n, int.CreateChecked(x), _p));
    }

    public override TReal CumulativeDistribution(TInteger x)
    {
        if (x < Minimum)
            return TReal.Zero;

        if (x >= Maximum)
            return TReal.One;

        return TReal.CreateSaturating(BinomialFunctions.CumulativeDistribution(_n, int.CreateChecked(x), _p));
    }

    public TReal LogCumulativeDistribution(TInteger x)
    {
        if (x < Minimum)
            return TReal.NegativeInfinity;

        if (x >= Maximum)
            return TReal.Zero;

        return TReal.CreateSaturating(BinomialFunctions.LogCumulativeDistribution(_n, int.CreateChecked(x), _p));
    }

    public TReal SurvivalFunction(TInteger x)
    {
        if (x < Minimum)
            return TReal.One;

        if (x >= Maximum)
            return TReal.Zero;

        return TReal.CreateSaturating(BinomialFunctions.SurvivalFunction(_n, int.CreateChecked(x), _p));
    }

    public TReal LogSurvivalFunction(TInteger x)
    {
        if (x < Minimum)
            return TReal.Zero;

        if (x >= Maximum)
            return TReal.NegativeInfinity;

        return TReal.CreateSaturating(BinomialFunctions.LogSurvivalFunction(_n, int.CreateChecked(x), _p));
    }

    public TReal HazardFunction(TInteger x)
    {
        if (x < Minimum || x > Maximum)
            return TReal.NaN;

        if (x == Maximum)
            return TReal.One;

        if (x == Minimum)
            return ProbabilityMass(x);

        var k = int.CreateChecked(x);

        var logMass = BinomialFunctions.LogProbabilityMass(_n, k, _p);
        var logSurvival = BinomialFunctions.LogSurvivalFunction(_n, k - 1, _p);

        return TReal.CreateSaturating(
            Math.Min(1.0, Math.Exp(logMass - logSurvival)));
    }

    public TReal FactorialMoment(int order)
    {
        return TReal.CreateSaturating(BinomialFunctions.FactorialMoment(_n, _p, order));
    }

    public TReal Cumulant(int order)
    {
        var cumulant = BernoulliCumulants.Calculate(_p, order);

        return TReal.CreateSaturating(_n * cumulant);
    }

    public TReal ProbabilityGeneratingFunction(TReal z)
    {
        if (!TReal.IsFinite(z) || z < TReal.Zero || z > TReal.One)
        {
            throw new ArgumentOutOfRangeException(nameof(z));
        }

        if (_n == 0 || z == TReal.One)
            return TReal.One;

        var value = double.CreateChecked(z);
        var logBase = double.LogP1(-_p * (1.0 - value));

        return TReal.CreateSaturating(Math.Exp(_n * logBase));
    }

    public override string ToString()
    {
        return $"Binomial Distribution [Trials = {{Trials}}, Probability = {{Probability}}]";
    }

    public override bool Equals(object? obj)
    {
        return obj is BinomialDistribution<TInteger, TReal> other && Trials.Equals(other.Trials) && Probability.Equals(other.Probability);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(typeof(BinomialDistribution<TInteger, TReal>), Trials, Probability);
    }
}