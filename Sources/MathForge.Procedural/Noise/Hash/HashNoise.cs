using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Hashing.Abstractions;
using MathForge.Noise.Abstractions.Options;
using MathForge.Noise.Abstractions.Scalar;
using MathForge.Noise.Infrastructure;
using MathForge.Numerics;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Conversion;

namespace MathForge.Noise.Hash;

/// <summary>Derives deterministic samples by hashing spatial coordinates.</summary>
/// <typeparam name="T">Numeric representation of sampling coordinates and values.</typeparam>
public sealed class HashNoise<T> : INoise1D<T>, INoise2D<T>, INoise3D<T>, INoise4D<T>
    where T : IFloatingPointIeee754<T>
{
    private readonly HashNoiseOptions<T> _options;
    private readonly IHash64 _hash;
    private readonly ulong _seed;

    /// <summary>Configures hash noise with the supplied settings or the default options.</summary>
    public HashNoise(HashNoiseOptions<T>? options = null)
    {
        _options = options ?? new HashNoiseOptions<T>();
        _hash = _options.Hash;
        _seed = _options.ResolveSeed();
    }

    /// <summary>Evaluates the noise field at the supplied 1D coordinates.</summary>
    public T Sample(T x) 
        => Output(Hash(_seed, x, _options.Offset.X));

    /// <summary>Evaluates the noise field at the supplied 2D coordinates.</summary>
    public T Sample(T x, T y)
    {
        var hash = Hash(_seed, x, _options.Offset.X);
        hash = Hash(hash, y, _options.Offset.Y);

        return Output(hash);
    }

    /// <summary>Evaluates the noise field at the supplied 3D coordinates.</summary>
    public T Sample(T x, T y, T z)
    {
        var hash = Hash(_seed, x, _options.Offset.X);
        hash = Hash(hash, y, _options.Offset.Y);
        hash = Hash(hash, z, _options.Offset.Z);

        return Output(hash);
    }

    /// <summary>Evaluates the noise field at the supplied 4D coordinates.</summary>
    public T Sample(T x, T y, T z, T w)
    {
        var hash = Hash(_seed, x, _options.Offset.X);
        hash = Hash(hash, y, _options.Offset.Y);
        hash = Hash(hash, z, _options.Offset.Z);
        hash = Hash(hash, w, _options.Offset.W);

        return Output(hash);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private ulong Hash(ulong seed, T coordinate, T offset)
    {
        coordinate = NoiseTransform<T>.Coordinate(coordinate, _options.Scale, offset);

        MathGuard.ThrowIfNotFinite(coordinate);

        var value = double.CreateChecked(coordinate);

        var bits = NumericUtils.AreEqual(value, 0.0)
            ? 0UL
            : BitConverter.DoubleToUInt64Bits(value);

        return _hash.Combine(seed, bits);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private T Output(ulong hash) 
        => NoiseTransform<T>.Output(RandomConvert.ToSigned<T>(hash), _options);
}