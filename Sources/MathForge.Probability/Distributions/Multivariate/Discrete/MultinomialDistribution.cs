using System.Numerics;
using MathForge.Abstractions;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Distributions.Univariate.Discrete.Binomial;
using MathForge.Numerical.SpecialFunctions.Gamma;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Multivariate.Discrete;

/// <summary>
/// Counts the outcomes of a fixed number of independent categorical trials.
/// </summary>
/// <typeparam name="T">The floating-point type used in calculations.</typeparam>
[Categories("Distributions", "Multivariate", "Discrete")]
public sealed class MultinomialDistribution<T> : IDiscreteDistribution<int[], T>, ISupport<int[]>
    where T : IFloatingPointIeee754<T>
{
    private readonly T[] _probabilities;
    private readonly T[] _suffix;

    /// <summary>
    /// Creates one trial with two equally likely outcomes.
    /// </summary>
    public MultinomialDistribution() : this(1, [T.One, T.One]) { }

    /// <summary>
    /// Creates the distribution. Nonnegative category weights are normalized to probabilities.
    /// </summary>
    public MultinomialDistribution(int trials, T[] weights)
    {
        MathGuard.ThrowIfNegative(trials);
        MathGuard.ThrowIfNull(weights);
       
        Trials = trials;
       
        _probabilities = ProbabilityWeights.Normalize<T>(weights);
        _suffix = new T[_probabilities.Length + 1];
      
        for (var index = _probabilities.Length - 1; index >= 0; index--)
            _suffix[index] = _suffix[index + 1] + _probabilities[index];
    }

    /// <summary>Gets the total number of trials.</summary>
    public int Trials { get; }

    /// <summary>Returns a copy of the category probabilities.</summary>
    public T[] Probabilities => (T[])_probabilities.Clone();

    /// <summary>Gets the number of outcome categories.</summary>
    public int Dimension => _probabilities.Length;

    /// <summary>Checks if all counts are nonnegative, allowed by the category probabilities and sum to the trial count.</summary>
    public bool Contains(int[] value)
    {
        if (value is null || value.Length != Dimension) return false;
        long total = 0;
        for (var index = 0; index < Dimension; index++)
        {
            if (value[index] < 0 || (value[index] > 0 && T.IsZero(_probabilities[index]))) return false;
            total += value[index];
            if (total > Trials) return false;
        }
        return total == Trials;
    }

    /// <summary>Gets the covariance matrix of the counts.</summary>
    public T[,] Covariance
    {
        get
        {
            var result = new T[Dimension, Dimension];
            var trials = T.CreateChecked(Trials);
            
            for (var row = 0; row < Dimension; row++)
            for (var column = 0; column < Dimension; column++)
                result[row, column] = trials * _probabilities[row] * ((row == column ? T.One : T.Zero) - _probabilities[column]);
            
            return result;
        }
    }

    /// <summary>Gets the expected counts.</summary>
    public T[] Mean => _probabilities.Select(probability => T.CreateChecked(Trials) * probability).ToArray();

    /// <inheritdoc />
    public T ProbabilityMass(int[] x) => T.Exp(LogProbabilityMass(x));

    /// <inheritdoc />
    public T LogProbabilityMass(int[] x)
    {
        MathGuard.ThrowIfNullOrLengthMismatch(x, _probabilities.Length, nameof(x));

        var count = 0L;
        var result = LogGammaFunction.Calculate(T.CreateChecked(Trials) + T.One);

        for (var index = 0; index < x.Length; index++)
        {
            if (x[index] < 0)
                return T.NegativeInfinity;

            count += x[index];

            if (x[index] == 0)
                continue;

            if (T.IsZero(_probabilities[index]))
                return T.NegativeInfinity;

            result += T.CreateChecked(x[index]) * T.Log(_probabilities[index]) - LogGammaFunction.Calculate(T.CreateChecked(x[index]) + T.One);
        }

        return count == Trials ? T.Min(result, T.Zero) : T.NegativeInfinity;
    }

    /// <inheritdoc />
    public int[] Sample(IRandom random)
    {
        MathGuard.ThrowIfNull(random);

        var result = new int[_probabilities.Length];
        var remaining = Trials;

        for (var index = 0; index < result.Length - 1 && remaining > 0; index++)
        {
            if (T.IsZero(_suffix[index]))
                break;

            var probability = T.Min(T.One, _probabilities[index] / _suffix[index]);

            result[index] = BinomialSampler<T>.Sample(random, remaining, probability);
            remaining -= result[index];
        }

        result[^1] = remaining;
        return result;
    }
}
