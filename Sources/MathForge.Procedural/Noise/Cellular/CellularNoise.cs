using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Hashing.Abstractions;
using MathForge.Noise.Abstractions.Scalar;
using MathForge.Noise.Infrastructure;
using MathForge.Numerics;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Conversion;

namespace MathForge.Noise.Cellular;

/// <summary>Derives noise from distances to jittered feature points in nearby cells.</summary>
/// <typeparam name="T">Numeric representation of sampling coordinates and values.</typeparam>
[UsedImplicitly]
public sealed class CellularNoise<T> : INoise1D<T>, INoise2D<T>, INoise3D<T>, INoise4D<T>
    where T : IFloatingPointIeee754<T>
{
    [InlineArray(4)]
    private struct Coordinates { private T _element; }

    private readonly CellularNoiseOptions<T> _options;
    private readonly ulong _seed;
    private readonly IHash64 _hash;

    /// <summary>Configures cellular noise with the supplied settings or the default options.</summary>
    public CellularNoise(CellularNoiseOptions<T>? options = null)
    {
        _options = options ?? new();

        MathGuard.ThrowIfNotProbability(_options.Jitter, MathGuardExceptionKind.OutOfRangeDefault, nameof(options.Jitter), null);

        _seed = _options.ResolveSeed();
        _hash = _options.Hash;
    }

    /// <summary>Evaluates the noise field at the supplied 1D coordinates.</summary>
    public T Sample(T x)
    {
        Coordinates coordinates = default;

        coordinates[0] = Coordinate(x, _options.Offset.X);

        return Evaluate(coordinates[..1]);
    }

    /// <summary>Evaluates the noise field at the supplied 2D coordinates.</summary>
    public T Sample(T x, T y)
    {
        Coordinates coordinates = default;

        coordinates[0] = Coordinate(x, _options.Offset.X);
        coordinates[1] = Coordinate(y, _options.Offset.Y);

        return Evaluate(coordinates[..2]);
    }

    /// <summary>Evaluates the noise field at the supplied 3D coordinates.</summary>
    public T Sample(T x, T y, T z)
    {
        Coordinates coordinates = default;

        coordinates[0] = Coordinate(x, _options.Offset.X);
        coordinates[1] = Coordinate(y, _options.Offset.Y);
        coordinates[2] = Coordinate(z, _options.Offset.Z);

        return Evaluate(coordinates[..3]);
    }

    /// <summary>Evaluates the noise field at the supplied 4D coordinates.</summary>
    public T Sample(T x, T y, T z, T w)
    {
        Coordinates coordinates = default;

        coordinates[0] = Coordinate(x, _options.Offset.X);
        coordinates[1] = Coordinate(y, _options.Offset.Y);
        coordinates[2] = Coordinate(z, _options.Offset.Z);
        coordinates[3] = Coordinate(w, _options.Offset.W);

        return Evaluate(coordinates[..4]);
    }

    private T Evaluate(ReadOnlySpan<T> coordinates)
    {
        var dimensions = coordinates.Length;

        Span<long> cells = stackalloc long[4];
        Span<int> offsets = stackalloc int[4];

        Coordinates fractions = default;
        Coordinates delta = default;

        for (var i = 0; i < dimensions; i++)
        {
            MathGuard.ThrowIfNotFinite(coordinates[i]);

            var floor = T.Floor(coordinates[i]);

            cells[i] = long.CreateChecked(floor);
            fractions[i] = coordinates[i] - floor;
        }

        var f1 = T.PositiveInfinity;
        var f2 = T.PositiveInfinity;
        var nearestHash = 0UL;

        var radius = 0;

        while (true)
        {
            var width = radius * 2 + 1;
            var count = 1;

            for (var i = 0; i < dimensions; i++)
                count *= width;

            for (var index = 0; index < count; index++)
            {
                var remaining = index;
                var hash = _seed;
                var boundary = false;

                for (var axis = 0; axis < dimensions; axis++)
                {
                    var offset = remaining % width - radius;

                    remaining /= width;
                    offsets[axis] = offset;

                    boundary |= Math.Abs(offset) == radius;

                    var cell = unchecked(cells[axis] + offset);

                    hash = _hash.Combine(hash, unchecked((ulong)cell));
                }

                if (!boundary)
                    continue;

                var pointHash = hash;

                for (var axis = 0; axis < dimensions; axis++)
                {
                    pointHash = _hash.Combine(pointHash, (ulong)axis);

                    var random = T.CreateChecked(RandomConvert.ToDouble(pointHash));
                    var position = Fractions<T>.Half + (random - Fractions<T>.Half) * _options.Jitter;

                    delta[axis] = T.CreateChecked(offsets[axis]) + position - fractions[axis];
                }

                var distance = CalculateDistance(delta[..dimensions]);

                if (NumericUtils.LessThan(distance, f1))
                {
                    f2 = f1;
                    f1 = distance;
                    nearestHash = hash;
                }
                else if (NumericUtils.LessThan(distance, f2))
                {
                    f2 = distance;
                }
            }

            var bound = T.CreateChecked(radius);

            if (_options.Distance == CellularDistance.EuclideanSquared) 
                bound *= bound;

            if (NumericUtils.LessThanOrEqual(f2, bound))
                break;

            radius++;
        }

        return Output(f1, f2, nearestHash);
    }

    private T CalculateDistance(ReadOnlySpan<T> delta)
    {
        var result = T.Zero;

        switch (_options.Distance)
        {
            case CellularDistance.Euclidean:
            case CellularDistance.EuclideanSquared:

                foreach (var value in delta)
                    result += value * value;

                return _options.Distance == CellularDistance.Euclidean ? T.Sqrt(result) : result;

            case CellularDistance.Manhattan:

                foreach (var value in delta)
                    result += T.Abs(value);

                return result;

            case CellularDistance.Chebyshev:

                foreach (var value in delta)
                    result = T.Max(result, T.Abs(value));

                return result;

            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    private T Output(T f1, T f2, ulong hash)
    {
        var value = _options.Type switch
        {
            CellularType.F1 => f1,
            CellularType.F2 => f2,
            CellularType.F2MinusF1 => f2 - f1,
            CellularType.F1PlusF2 => f1 + f2,
            CellularType.F1MultiplyF2 => f1 * f2,
            CellularType.F1DivideF2 => NumericUtils.AreEqual(f2, T.Zero) ? T.Zero : f1 / f2,
            CellularType.CellValue => RandomConvert.ToSigned<T>(hash),
            _ => throw new ArgumentOutOfRangeException()
        };

        if (_options.Type == CellularType.CellValue)
            return NoiseTransform<T>.Output(value, _options);

        return NoiseTransform<T>.Output(value, _options with { Normalize01 = false });
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private T Coordinate(T value, T offset) 
        => NoiseTransform<T>.Coordinate(value, _options.Scale, offset);
}