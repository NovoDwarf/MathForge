using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Noise.Abstractions.Scalar;
using MathForge.Noise.Abstractions.Vector;
using MathForge.Noise.Infrastructure;
using MathForge.Numerics.Constants;
using MathForge.Numerics.Exceptions;

namespace MathForge.Noise.Geometry;

/// <summary>Computes a spatial vector field from the curl of a noise potential.</summary>
/// <typeparam name="T">Numeric representation of sampling coordinates and values.</typeparam>
public sealed class CurlNoise3D<T> : IVectorNoise3D<T>
    where T : IFloatingPointIeee754<T>
{
    private readonly INoise3D<T> _noiseX;
    private readonly INoise3D<T> _noiseY;
    private readonly INoise3D<T> _noiseZ;

    private readonly CurlNoiseOptions<T> _options;

    private readonly T _epsilon;
    private readonly T _factor;

    /// <summary>Builds a three-dimensional curl field from noise potentials.</summary>
    public CurlNoise3D(INoise3D<T> noiseX, INoise3D<T> noiseY, INoise3D<T> noiseZ, CurlNoiseOptions<T>? options = null)
    {
        MathGuard.ThrowIfNull(noiseX);
        MathGuard.ThrowIfNull(noiseY);
        MathGuard.ThrowIfNull(noiseZ);

        _noiseX = noiseX;
        _noiseY = noiseY;
        _noiseZ = noiseZ;

        _options = options ?? new();

        _epsilon = _options.Epsilon;

        MathGuard.ThrowIfNotPositiveFinite(_epsilon, MathGuardExceptionKind.OutOfRangeDefault, nameof(options.Epsilon), null);

        _factor = _options.Amplitude * _options.Scale
                  / (Numbers<T>.Two * _epsilon);
    }

    /// <summary>Evaluates the vector field at the supplied 3D coordinates.</summary>
    public (T X, T Y, T Z) Sample(T x, T y, T z)
    {
        x = NoiseTransform<T>.Coordinate(
            x, _options.Scale, _options.Offset.X);

        y = NoiseTransform<T>.Coordinate(
            y, _options.Scale, _options.Offset.Y);

        z = NoiseTransform<T>.Coordinate(
            z, _options.Scale, _options.Offset.Z);

        var dAzDy = DerivativeY(_noiseZ, x, y, z);
        var dAyDz = DerivativeZ(_noiseY, x, y, z);

        var dAxDz = DerivativeZ(_noiseX, x, y, z);
        var dAzDx = DerivativeX(_noiseZ, x, y, z);

        var dAyDx = DerivativeX(_noiseY, x, y, z);
        var dAxDy = DerivativeY(_noiseX, x, y, z);

        return (
            (dAzDy - dAyDz) * _factor,
            (dAxDz - dAzDx) * _factor,
            (dAyDx - dAxDy) * _factor
        );
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private T DerivativeX(INoise3D<T> noise, T x, T y, T z)
    {
        return noise.Sample(x + _epsilon, y, z)
             - noise.Sample(x - _epsilon, y, z);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private T DerivativeY(INoise3D<T> noise, T x, T y, T z)
    {
        return noise.Sample(x, y + _epsilon, z)
             - noise.Sample(x, y - _epsilon, z);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private T DerivativeZ(INoise3D<T> noise, T x, T y, T z)
    {
        return noise.Sample(x, y, z + _epsilon)
             - noise.Sample(x, y, z - _epsilon);
    }
}