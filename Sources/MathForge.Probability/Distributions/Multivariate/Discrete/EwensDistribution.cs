using System.Numerics;
using MathForge.Abstractions;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Numerical.SpecialFunctions.Gamma;
using MathForge.Numerical.Stability;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics.Logarithmic;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Multivariate.Discrete;

/// <summary>Ewens sampling formula on cycle counts: outcome[j-1] counts groups of size j.</summary>
/// <typeparam name="T">The floating-point type used in calculations.</typeparam>
[Categories("Distributions", "Multivariate", "Discrete")]
public sealed class EwensDistribution<T> : IDiscreteDistribution<int[], T>, ISupport<int[]>
    where T : IFloatingPointIeee754<T>
{
    private readonly T _logNormalizer;

    /// <summary>
    /// Creates the one-element law with concentration one.
    /// </summary>
    public EwensDistribution() : this(1, T.One) { }

    /// <summary>
    /// Creates a law on partitions of a fixed positive sample size with positive concentration.
    /// </summary>
    public EwensDistribution(int sampleSize, T theta)
    {
        MathGuard.ThrowIfNegativeOrZero(sampleSize);
        MathGuard.ThrowIfNotFinite(theta);
        MathGuard.ThrowIfNegativeOrZero(theta);

        SampleSize = sampleSize;
        Theta = theta;

        _logNormalizer = LogGammaFunction.Calculate(T.CreateChecked(sampleSize) + T.One);

        for (var index = 0; index < sampleSize; index++)
            _logNormalizer -= LogMath.LogAddExp(T.Log(theta), T.Log(T.CreateChecked(index)));
    }

    /// <summary>Gets the number of items partitioned.</summary>
    public int SampleSize { get; }

    /// <summary>Gets the concentration parameter.</summary>
    public T Theta { get; }

    /// <summary>Gets the number of possible group sizes.</summary>
    public int Dimension => SampleSize;

    /// <summary>Tests whether the counts form a partition of the sample size.</summary>
    public bool Contains(int[] value)
    {
        if (value is null || value.Length != SampleSize) return false;
        long count = 0;
        for (var index = 0; index < value.Length; index++)
        {
            if (value[index] < 0) return false;
            count += (long)(index + 1) * value[index];
            if (count > SampleSize) return false;
        }
        return count == SampleSize;
    }

    /// <summary>Gets the expected number of groups of each size.</summary>
    public T[] Mean
    {
        get
        {
            var result = new T[SampleSize];
            var logTheta = T.Log(Theta);
            var logRatio = T.Zero;
           
            for (var index = 0; index < SampleSize; index++)
            {
                var count = T.CreateChecked(SampleSize - index);
               
                logRatio += T.Log(count) - LogMath.LogAddExp(logTheta, T.Log(count - T.One));
                result[index] = T.Exp(logTheta + logRatio - T.Log(T.CreateChecked(index + 1)));
            }
            
            return result;
        }
    }

    /// <inheritdoc />
    public T ProbabilityMass(int[] x) => T.Exp(LogProbabilityMass(x));

    /// <inheritdoc />
    public T LogProbabilityMass(int[] x)
    {
        MathGuard.ThrowIfNullOrLengthMismatch(x, SampleSize);

        var count = 0L;
        var result = _logNormalizer;

        for (var index = 0; index < x.Length; index++)
        {
            if (x[index] < 0)
                return T.NegativeInfinity;

            count += (long)(index + 1) * x[index];

            if (count > SampleSize)
                return T.NegativeInfinity;

            if (x[index] == 0)
                continue;

            result += T.CreateChecked(x[index]) * (T.Log(Theta) - T.Log(T.CreateChecked(index + 1))) - LogGammaFunction.Calculate(T.CreateChecked(x[index]) + T.One);
        }

        return count == SampleSize ? T.Min(T.Zero, result) : T.NegativeInfinity;
    }

    /// <inheritdoc />
    public int[] Sample(IRandom random)
    {
        MathGuard.ThrowIfNull(random);

        var groupByItem = new int[SampleSize];
        var groupSizes = new int[SampleSize];

        for (var index = 0; index < SampleSize; index++)
        {
            var newGroup = index == 0 || random.NextFloatingPoint<T>() < RatioMath.FractionOfSum(Theta, T.CreateChecked(index));
            var group = newGroup ? index : groupByItem[random.Next(index)];

            groupByItem[index] = group;
            groupSizes[group]++;
        }

        var counts = new int[SampleSize];

        foreach (var size in groupSizes)
            if (size > 0) counts[size - 1]++;

        return counts;
    }
}
