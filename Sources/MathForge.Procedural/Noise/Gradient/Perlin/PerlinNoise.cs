using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Noise.Abstractions.Scalar;
using MathForge.Noise.Infrastructure;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Generators.SplitMix;

namespace MathForge.Noise.Gradient.Perlin;

public sealed partial class PerlinNoise<T> : INoise1D<T>, INoise2D<T>, INoise3D<T>, INoise4D<T>
    where T : IFloatingPointIeee754<T>
{
    private readonly PerlinNoiseOptions<T> _options;
    private readonly PermutationTable _permutation;
    private readonly int _mask;

    /// <summary>Configures Perlin noise with the supplied settings or the default options.</summary>
    public PerlinNoise(PerlinNoiseOptions<T>? options = null)
    {
        _options = options ?? new();

        MathGuard.ThrowIfNotPowerOfTwo(_options.Size);
        MathGuard.ThrowIfLessThan(_options.Size, 16);

        var random = new SplitMix64(_options.ResolveSeed());

        _permutation = new PermutationTable(random, _options.Size);
        _mask = _permutation.Size - 1;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ApplyInput(ref T x, ref T y, ref T z, ref T w)
    {
        x = Coordinate(x, _options.Offset.X);
        y = Coordinate(y, _options.Offset.Y);
        z = Coordinate(z, _options.Offset.Z);
        w = Coordinate(z, _options.Offset.W);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private T Coordinate(T value, T offset) 
        => NoiseTransform<T>.Coordinate(value, _options.Scale, offset);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private T ApplyOutput(T value, T magnitude) 
        => NoiseTransform<T>.Output(value, magnitude, _options);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private int GetCell(ref T coordinate)
    {
        MathGuard.ThrowIfNotFinite(coordinate);

        var floor = T.Floor(coordinate);
        coordinate -= floor;
        var index = floor % T.CreateChecked(_permutation.Size);

        return int.CreateChecked(index) & _mask;
    }
}