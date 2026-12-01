using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Noises.Abstractions;
using MathForge.Noises.Options;
using MathForge.Numerics.Exceptions;
using MathForge.Random.Generators;

namespace MathForge.Noises.Gradient;

public sealed partial class PerlinNoise<T> : INoise<T> where T : IFloatingPointIeee754<T>
{
    private readonly PerlinNoiseOptions<T> _options;
    private readonly PermutationTable _permutation;
    private readonly int _mask;

    public PerlinNoise(PerlinNoiseOptions<T>? options = null)
    {
        _options = options ?? new PerlinNoiseOptions<T>();

        MathArgumentException.ThrowIfNotPowerOfTwo(_options.Size);
        MathArgumentException.ThrowIfLessThan(_options.Size, 16);

        var random = _options.Seed == -1
            ? _options.Random 
            : new SplitMix64(_options.Seed);

        _permutation = new PermutationTable(random, _options.Size);
        _mask = _permutation.Size - 1;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ApplyInput(ref T x, ref T y, ref T z)
    {
        x = x * _options.Scale + _options.Offset.X;
        y = y * _options.Scale + _options.Offset.Y;
        z = z * _options.Scale + _options.Offset.Z;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private T ApplyOutput(T value, T magnitude)
    {
        if (_options.Normalize01)
            value = (value / magnitude + T.One) * T.CreateChecked(0.5f);

        if (_options.Invert) 
            value = _options.Normalize01 ? T.One - value : -value;
        
        if (_options.Power != T.One) 
            value = T.CopySign(T.Pow(T.Abs(value), _options.Power), value);

        value = value * _options.Amplitude + _options.Bias;

        return _options.Clamp01
            ? T.Clamp(value, T.Zero, T.One)
            : value;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private int GetCell(ref T coordinate)
    {
        MathArgumentException.ThrowIfNotFinite(coordinate);

        var floor = T.Floor(coordinate);

        coordinate -= floor;
        
        if (floor is >= int.MinValue and < 2147483648)
            return (int)floor & _mask;

        return (int)(floor % _permutation.Size) & _mask;
    }
    
}