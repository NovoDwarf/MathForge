using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Hashing.Abstractions;
using MathForge.Noise.Abstractions.Scalar;
using MathForge.Noise.Infrastructure;
using MathForge.Random.Conversion;

namespace MathForge.Noise.Spectral;

/// <summary>Produces a hash-based noise value at the requested coordinates.</summary>
/// <typeparam name="T">Numeric representation of sampling coordinates and values.</typeparam>
public sealed class WhiteNoise<T> : INoise1D<T>, INoise2D<T>, INoise3D<T>, INoise4D<T>
    where T : IFloatingPointIeee754<T>
{
    private readonly WhiteNoiseOptions<T> _options;
    private readonly IHash64 _hash;
    private readonly ulong _seed;

    /// <summary>Configures white noise with the supplied settings or the default options.</summary>
    public WhiteNoise(WhiteNoiseOptions<T>? options = null)
    {
        _options = options ?? new();
        _seed = _options.ResolveSeed();
        _hash = _options.Hash;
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
        
        var cell = long.CreateChecked(T.Floor(coordinate));

        return _hash.Combine(seed, unchecked((ulong)cell));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private T Output(ulong hash) 
        => NoiseTransform<T>.Output(RandomConvert.ToSigned<T>(hash), _options);
}