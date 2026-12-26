using System.Numerics;
using MathForge.Abstractions;
using MathForge.Characteristics.Support;
using MathForge.Core.Attributes;
using MathForge.Distributions.Univariate.Continuous.Normal;
using MathForge.LinearAlgebra.Matrices;
using MathForge.Numerical.LinearAlgebra.Decompositions;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Abstractions;

namespace MathForge.Distributions.Multivariate.Continuous;

/// <summary>
/// Multivariate normal law with a finite location vector and positive-definite covariance matrix.
/// </summary>
/// <typeparam name="T">The floating-point type used in calculations.</typeparam>
[Categories("Distributions", "Multivariate", "Continuous")]
public sealed class NormalMultivariateDistribution<T> : IDistribution<T[]>, ISupport<T[]>
    where T : IFloatingPointIeee754<T>
{
    private readonly T[] _mean;
    private readonly Matrix<T> _covariance;
    private readonly Matrix<T> _lower;

    /// <summary>
    /// Creates the two-dimensional standard normal law.
    /// </summary>
    public NormalMultivariateDistribution() : this([T.Zero, T.Zero], Matrix<T>.Identity(2)) { }

    /// <summary>
    /// Creates a normal distribution with the supplied location and covariance.
    /// </summary>
    public NormalMultivariateDistribution(T[] mean, Matrix<T> covariance)
    {
        MathGuard.ThrowIfNull(mean);
        MathGuard.ThrowIfNull(covariance);
        MathGuard.ThrowIfEmpty(mean);
        MathGuard.ThrowIfAnyNotFinite(mean);
        MathGuard.ThrowIfNotEquals(mean.Length, covariance.Rows, nameof(mean));

        _mean = (T[])mean.Clone();
        _covariance = covariance.Clone();
        _lower = CholeskyDecomposition<T>.Factor(_covariance).Lower();

        for (var row = 0; row < Dimension; row++)
            LogSqrtDeterminant += T.Log(_lower[row, row]);
    }

    /// <summary>Gets the dimension of the outcome.</summary>
    public int Dimension => _mean.Length;

    /// <summary>Returns a copy of the mean vector.</summary>
    public T[] Mean => (T[])_mean.Clone();

    /// <summary>Returns a copy of the covariance matrix.</summary>
    public Matrix<T> Covariance => _covariance.Clone();

    /// <summary>Gets the unique mode, equal to the mean vector.</summary>
    public T[] Mode => Mean;

    /// <summary>Checks whether the point is finite and has the outcome dimension.</summary>
    public bool Contains(T[] value) => value is not null && value.Length == Dimension && value.All(T.IsFinite);

    internal T LogSqrtDeterminant { get; }

    /// <summary>
    /// Evaluates the density.
    /// </summary>
    public T ProbabilityDensity(T[] x)
        => T.Exp(LogProbabilityDensity(x));

    /// <summary>
    /// Evaluates the logarithm of the density without explicitly inverting the covariance matrix.
    /// </summary>
    public T LogProbabilityDensity(T[] x)
        => -T.CreateChecked(Dimension) / (T.One + T.One) * T.Log(T.Tau) - LogSqrtDeterminant - T.Exp(LogSquaredDistance(x) - T.Log(T.One + T.One));

    internal T LogSquaredDistance(T[] x)
    {
        MathGuard.ThrowIfNullOrLengthMismatch(x, Dimension);
        if (x.Any(T.IsNaN))
            return T.NaN;

        if (x.Any(T.IsInfinity))
            return T.PositiveInfinity;

        var standardized = new T[Dimension];
        var scale = T.Zero;

        for (var index = 0; index < Dimension; index++)
            scale = T.Max(scale, T.Abs(x[index] - _mean[index]));

        if (T.IsZero(scale))
            return T.NegativeInfinity;

        if (T.IsInfinity(scale))
            scale = T.BitDecrement(T.PositiveInfinity);

        var maximum = T.Zero;
        var scaledSquares = T.Zero;

        for (var row = 0; row < Dimension; row++)
        {
            var difference = x[row] - _mean[row];
            var value = T.IsInfinity(difference) ? x[row] / scale - _mean[row] / scale : difference / scale;

            for (var column = 0; column < row; column++)
                value = T.FusedMultiplyAdd(-_lower[row, column], standardized[column], value);

            value /= _lower[row, row];

            if (T.IsInfinity(value))
                return T.PositiveInfinity;

            if (T.IsNaN(value))
                return T.NaN;

            standardized[row] = value;

            var magnitude = T.Abs(value);

            if (magnitude > maximum)
            {
                var ratio = maximum / magnitude;
                scaledSquares = T.One + scaledSquares * ratio * ratio;
                maximum = magnitude;
            }
            else if (magnitude > T.Zero)
            {
                var ratio = magnitude / maximum;
                scaledSquares += ratio * ratio;
            }
        }
        return T.IsZero(maximum) ? T.NegativeInfinity : (T.One + T.One) * (T.Log(scale) + T.Log(maximum)) + T.Log(scaledSquares);
    }

    internal (T Phase, T Quadratic) CharacteristicArguments(T[] t)
    {
        MathGuard.ThrowIfNullOrLengthMismatch(t, Dimension);
        MathGuard.ThrowIfAnyNotFinite(t);

        var phase = T.Zero;
        var quadratic = T.Zero;

        for (var column = 0; column < Dimension; column++)
        {
            phase = T.FusedMultiplyAdd(t[column], _mean[column], phase);

            var coordinate = T.Zero;

            for (var row = column; row < Dimension; row++)
                coordinate = T.FusedMultiplyAdd(_lower[row, column], t[row], coordinate);

            quadratic = T.FusedMultiplyAdd(coordinate, coordinate, quadratic);
        }
        return (phase, quadratic);
    }

    /// <inheritdoc />
    public T[] Sample(IRandom random) => SampleScaled(random, T.One);

    internal T[] SampleScaled(IRandom random, T scale)
    {
        MathGuard.ThrowIfNull(random);

        var standard = new T[Dimension];

        NormalSampler<T>.Fill(random, standard);

        var result = new T[Dimension];

        for (var row = 0; row < Dimension; row++)
        {
            var value = T.Zero;

            for (var column = 0; column <= row; column++)
                value = T.FusedMultiplyAdd(_lower[row, column], standard[column], value);

            result[row] = T.FusedMultiplyAdd(scale, value, _mean[row]);
        }

        return result;
    }
}
