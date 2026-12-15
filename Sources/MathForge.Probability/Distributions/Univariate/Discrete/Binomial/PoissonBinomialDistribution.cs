using System.Numerics;
using MathForge.Characteristics.GeneratingFunctions;
using MathForge.Characteristics.Modality;
using MathForge.Characteristics.Moments;
using MathForge.Characteristics.Reliability;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Functions.Binomial;
using MathForge.Intervals;
using MathForge.Numerical.Summation;
using MathForge.Numerics.Tables;
using MathForge.Random.Abstractions;
using MathForge.Sampling.Discrete;
using MathForge.Sampling.Discrete.Binomial;

namespace MathForge.Distributions.Univariate.Discrete.Binomial;

[Categories("Distributions", "Univariate", "Discrete", "Finite")]
public sealed partial class PoissonBinomialDistribution<TInteger, TReal>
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
    private readonly double[] _probabilities;
    private readonly double[] _activeProbabilities;

    private readonly int _offset;

    private readonly double _mean;
    private readonly double _variance;
    private readonly double _thirdCumulant;
    private readonly double _fourthCumulant;

    private readonly Lazy<PoissonBinomialTable> _table;
    private readonly Lazy<IReadOnlyList<TInteger>> _modes;

    public PoissonBinomialDistribution()
        : this([
            TReal.CreateChecked(0.3),
            TReal.CreateChecked(0.7)
        ])
    { }

    public PoissonBinomialDistribution(
        IEnumerable<TReal> probabilities)
    {
        ArgumentNullException.ThrowIfNull(probabilities);

        var values = probabilities.ToArray();

        foreach (var probability in values)
        {
            if (!TReal.IsFinite(probability) ||
                probability < TReal.Zero ||
                probability > TReal.One)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(probabilities),
                    "All probabilities must be finite and in [0, 1].");
            }
        }

        // Canonical representation:
        // the order of independent trials is irrelevant.
        Array.Sort(values);

        Probabilities = Array.AsReadOnly(values);

        _probabilities = Array.ConvertAll(
            values,
            static p => double.CreateChecked(p));

        _offset = _probabilities.Count(p => p == 1.0);

        _activeProbabilities =
        [
            .. _probabilities
                .Where(p => p > 0.0 && p < 1.0)
        ];

        Minimum = TInteger.CreateChecked(_offset);

        Maximum = TInteger.CreateChecked(
            _offset + _activeProbabilities.Length);

        var mean = new CompensatedSum<double>();
        var variance = new CompensatedSum<double>();
        var third = new CompensatedSum<double>();
        var fourth = new CompensatedSum<double>();

        foreach (var p in _probabilities)
        {
            var q = 1.0 - p;
            var pq = p * q;

            mean.Add(p);
            variance.Add(pq);
            third.Add(pq * (q - p));
            fourth.Add(pq * (1.0 - 6.0 * pq));
        }

        _mean = mean.Value;
        _variance = variance.Value;
        _thirdCumulant = third.Value;
        _fourthCumulant = fourth.Value;

        _table = new Lazy<PoissonBinomialTable>(() => new PoissonBinomialTable(_activeProbabilities));
        _modes = new Lazy<IReadOnlyList<TInteger>>(CalculateModes);
    }

    public IReadOnlyList<TReal> Probabilities { get; }

    public int TrialCount => _probabilities.Length;

    public int ActiveTrialCount => _activeProbabilities.Length;

    public int DeterministicSuccessCount => _offset;

    public int DeterministicFailureCount => TrialCount - ActiveTrialCount - _offset;

    public TInteger Minimum { get; }

    public TInteger Maximum { get; }

    public DiscreteInterval<TInteger> Support => DiscreteInterval.Closed(Minimum, Maximum);

    public bool Contains(TInteger value) => value >= Minimum && value <= Maximum;

    public bool IsDegenerate => ActiveTrialCount == 0;

    public TReal Mean => TReal.CreateSaturating(_mean);

    public TReal Variance => TReal.CreateSaturating(_variance);

    public TReal StandardDeviation => TReal.CreateSaturating(Math.Sqrt(_variance));

    public TReal Skewness => IsDegenerate ? TReal.NaN : TReal.CreateSaturating(_thirdCumulant / (_variance * Math.Sqrt(_variance)));

    public TReal ExcessKurtosis => IsDegenerate ? TReal.NaN : TReal.CreateSaturating(_fourthCumulant / (_variance * _variance));

    public IReadOnlyList<TInteger> Modes => _modes.Value;

    public override TInteger Sample(IRandom random)
    {
        ArgumentNullException.ThrowIfNull(random);

        var successes = _offset + PoissonBinomialSampler.Sample(random, _activeProbabilities);

        return TInteger.CreateChecked(successes);
    }

    public override TInteger Quantile(TReal p)
    {
        ValidateProbability(p);

        if (IsDegenerate || p == TReal.Zero)
            return Minimum;

        if (p == TReal.One)
            return Maximum;

        var index = _table.Value.Quantile(
            double.CreateChecked(p));

        return TInteger.CreateChecked(_offset + index);
    }

    public override TReal ProbabilityMass(TInteger x)
    {
        if (x < Minimum || x > Maximum)
            return TReal.Zero;

        if (IsDegenerate)
            return TReal.One;

        return TReal.CreateSaturating(
            _table.Value.ProbabilityMass(GetIndex(x)));
    }

    public override TReal LogProbabilityMass(TInteger x)
    {
        if (x < Minimum || x > Maximum)
            return TReal.NegativeInfinity;

        if (IsDegenerate)
            return TReal.Zero;

        return TReal.CreateSaturating(
            _table.Value.LogProbabilityMass(GetIndex(x)));
    }

    public override TReal CumulativeDistribution(TInteger x)
    {
        if (x < Minimum)
            return TReal.Zero;

        if (x >= Maximum)
            return TReal.One;

        return TReal.CreateSaturating(
            _table.Value.CumulativeDistribution(GetIndex(x)));
    }

    public TReal LogCumulativeDistribution(TInteger x)
    {
        if (x < Minimum)
            return TReal.NegativeInfinity;

        if (x >= Maximum)
            return TReal.Zero;

        return TReal.CreateSaturating(
            _table.Value.LogCumulativeDistribution(GetIndex(x)));
    }

    public TReal SurvivalFunction(TInteger x)
    {
        if (x < Minimum)
            return TReal.One;

        if (x >= Maximum)
            return TReal.Zero;

        return TReal.CreateSaturating(
            _table.Value.SurvivalFunction(GetIndex(x)));
    }

    public TReal LogSurvivalFunction(TInteger x)
    {
        if (x < Minimum)
            return TReal.Zero;

        if (x >= Maximum)
            return TReal.NegativeInfinity;

        return TReal.CreateSaturating(
            _table.Value.LogSurvivalFunction(GetIndex(x)));
    }

    public TReal HazardFunction(TInteger x)
    {
        if (x < Minimum || x > Maximum)
            return TReal.NaN;

        if (x == Maximum)
            return TReal.One;

        return TReal.CreateSaturating(
            _table.Value.HazardFunction(GetIndex(x)));
    }

    public TReal Cumulant(int order)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(order);

        if (order == 1)
            return Mean;

        if (order == 2)
            return Variance;

        if (order == 3)
            return TReal.CreateSaturating(_thirdCumulant);

        if (order == 4)
            return TReal.CreateSaturating(_fourthCumulant);

        var sum = new CompensatedSum<double>();

        foreach (var p in _activeProbabilities)
        {
            sum.Add(
                BernoulliCumulants.Calculate(p, order));
        }

        return TReal.CreateSaturating(sum.Value);
    }

    public TReal FactorialMoment(int order)
    {
        return TReal.CreateSaturating(PoissonBinomialFunctions.FactorialMoment(_probabilities, order));
    }

    public TReal ProbabilityGeneratingFunction(TReal z)
    {
        if (!TReal.IsFinite(z) || z < TReal.Zero || z > TReal.One)
        {
            throw new ArgumentOutOfRangeException(nameof(z));
        }

        if (z == TReal.One)
            return TReal.One;

        return TReal.CreateSaturating(PoissonBinomialFunctions.ProbabilityGeneratingFunction(_probabilities, double.CreateChecked(z)));
    }

    private int GetIndex(TInteger x)
    {
        return int.CreateChecked(x) - _offset;
    }

    private IReadOnlyList<TInteger> CalculateModes()
    {
        if (IsDegenerate)
            return Array.AsReadOnly([Minimum]);

        var modes = _table.Value.GetModes();

        return Array.AsReadOnly(
            Array.ConvertAll(
                modes,
                k => TInteger.CreateChecked(_offset + k)));
    }

    public override string ToString()
        => $"Poisson-Binomial Distribution " +
           $"[Trials = {TrialCount}, Mean = {Mean}]";

    public override bool Equals(object? obj)
    {
        return obj is PoissonBinomialDistribution<TInteger, TReal> other
            && Probabilities.SequenceEqual(other.Probabilities);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();

        hash.Add(typeof(
            PoissonBinomialDistribution<TInteger, TReal>));

        foreach (var probability in Probabilities)
            hash.Add(probability);

        return hash.ToHashCode();
    }
}