using MathForge.Numerics.Exceptions;
using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Noise.Abstractions.Scalar;
using MathForge.Noise.Infrastructure;
using MathForge.Numerics.Constants;

namespace MathForge.Noise.Fractal;

/// <summary>Combines scaled octaves of a source noise field.</summary>
/// <typeparam name="T">Numeric representation of sampling coordinates and values.</typeparam>
public sealed class FractalNoise<T> : INoise1D<T>, INoise2D<T>, INoise3D<T>, INoise4D<T>
    where T : IFloatingPointIeee754<T>
{
    private readonly record struct Octave(T Frequency, T Amplitude);

    private readonly FractalNoiseOptions<T> _options;
    private readonly Octave[] _octaves;

    private readonly INoise1D<T>? _noise1D;
    private readonly INoise2D<T>? _noise2D;
    private readonly INoise3D<T>? _noise3D;
    private readonly INoise4D<T>? _noise4D;

    /// <summary>Configures fractal noise using the supplied source and options.</summary>
    public FractalNoise(INoise<T> noise, FractalNoiseOptions<T>? options = null)
    {
        MathGuard.ThrowIfNull(noise);

        _options = options ?? new();

        ArgumentOutOfRangeException.ThrowIfLessThan(_options.Octaves, 1);

        _noise1D = noise as INoise1D<T>;
        _noise2D = noise as INoise2D<T>;
        _noise3D = noise as INoise3D<T>;
        _noise4D = noise as INoise4D<T>;

        _octaves = CreateOctaves();
    }

    private Octave[] CreateOctaves()
    {
        var octaves = new Octave[_options.Octaves];

        var frequency = T.One;
        var amplitude = T.One;
        var total = T.Zero;

        for (var i = 0; i < octaves.Length; i++)
        {
            octaves[i] = new Octave(frequency, amplitude);

            total += T.Abs(amplitude);

            frequency *= _options.Lacunarity;
            amplitude *= _options.Persistence;
        }

        if (!_options.NormalizeAmplitude) 
            return octaves;
        
        for (var i = 0; i < octaves.Length; i++) 
            octaves[i] = octaves[i] with { Amplitude = octaves[i].Amplitude / total };

        return octaves;
    }

    /// <summary>Evaluates the noise field at the supplied 1D coordinates.</summary>
    public T Sample(T x)
    {
        var noise = _noise1D ?? throw new NotSupportedException();

        x = Coordinate(x, _options.Offset.X);

        var total = T.Zero;

        foreach (var octave in _octaves)
        {
            var n = noise.Sample(x * octave.Frequency);
            total += Transform(n) * octave.Amplitude;
        }

        return Output(total);
    }

    /// <summary>Evaluates the noise field at the supplied 2D coordinates.</summary>
    public T Sample(T x, T y)
    {
        var noise = _noise2D ?? throw new NotSupportedException();

        x = Coordinate(x, _options.Offset.X);
        y = Coordinate(y, _options.Offset.Y);

        var total = T.Zero;

        foreach (var (f, amplitude) in _octaves)
        {
            var n = noise.Sample(x * f, y * f);

            total += Transform(n) * amplitude;
        }

        return Output(total);
    }

    /// <summary>Evaluates the noise field at the supplied 3D coordinates.</summary>
    public T Sample(T x, T y, T z)
    {
        var noise = _noise3D ?? throw new NotSupportedException();

        x = Coordinate(x, _options.Offset.X);
        y = Coordinate(y, _options.Offset.Y);
        z = Coordinate(z, _options.Offset.Z);

        var total = T.Zero;

        foreach (var (f, amplitude) in _octaves)
        {
            var n = noise.Sample(x * f, y * f, z * f);

            total += Transform(n) * amplitude;
        }

        return Output(total);
    }

    /// <summary>Evaluates the noise field at the supplied 4D coordinates.</summary>
    public T Sample(T x, T y, T z, T w)
    {
        var noise = _noise4D ?? throw new NotSupportedException();

        x = Coordinate(x, _options.Offset.X);
        y = Coordinate(y, _options.Offset.Y);
        z = Coordinate(z, _options.Offset.Z);
        w = Coordinate(w, _options.Offset.W);

        var total = T.Zero;

        foreach (var (f, amplitude) in _octaves)
        {
            var n = noise.Sample(x * f, y * f, z * f, w * f);

            total += Transform(n) * amplitude;
        }

        return Output(total);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private T Coordinate(T value, T offset) => NoiseTransform<T>.Coordinate(value, _options.Scale, offset);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private T Output(T value) => NoiseTransform<T>.Output(value, _options);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private T Transform(T value)
    {
        return _options.Type switch
        {
            FractalType.FBM => value,
            FractalType.Billow => T.Abs(value),
            FractalType.Turbulence => Numbers<T>.Two * T.Abs(value) - T.One,
            FractalType.Ridged => Ridged(value),

            _ => throw new ArgumentOutOfRangeException()
        };
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static T Ridged(T value)
    {
        var ridge = T.One - T.Abs(value);

        return ridge * ridge;
    }
}