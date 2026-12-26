using System.Numerics;
using MathForge.Abstractions;
using MathForge.Characteristics.Entropy;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Numerics.Exceptions;
using MathForge.Numerics;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Directional.Circular;

/// <summary>Uniform angle in radians on one turn, represented by [0, 2*pi).</summary>
/// <typeparam name="T">The floating-point type used in calculations.</typeparam>
[Categories("Distributions", "Circular", "Univariate")]
public sealed class CircularUniformDistribution<T> : IContinuousDistribution<T>, 
    ISupport<T>,
    IDifferentialEntropy<T>
    where T : IFloatingPointIeee754<T>
{
    /// <summary>Checks membership in the canonical half-open turn.</summary>
    public bool Contains(T value) => value >= T.Zero && value < T.Tau;

    /// <summary>Gets the differential entropy with respect to the angle in radians.</summary>
    public T DifferentialEntropy => T.Log(T.Tau);

    /// <summary>Evaluates the density in radians, using the canonical support [0, 2*pi).</summary>
    public T ProbabilityDensity(T x)
        => T.IsNaN(x) ? T.NaN : x >= T.Zero && x < T.Tau ? T.One / T.Tau : T.Zero;

    /// <inheritdoc />
    public T LogProbabilityDensity(T x)
        => T.Log(ProbabilityDensity(x));

    /// <inheritdoc />
    public T CumulativeDistribution(T x)
        => T.Clamp(x / T.Tau, T.Zero, T.One);

    /// <inheritdoc />
    public T LogCumulativeDistribution(T x)
        => T.Log(CumulativeDistribution(x));

    /// <inheritdoc />
    public T Quantile(T p)
    {
        MathGuard.ThrowIfNotProbability(p);
        return T.Tau * p;
    }

    /// <inheritdoc />
    public T Sample(IRandom random)
    {
        MathGuard.ThrowIfNull(random);
        return T.Min(T.BitDecrement(T.Tau), T.Tau * random.NextFloatingPoint<T>());
    }
}
