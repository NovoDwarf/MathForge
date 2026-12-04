using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Noises.Abstractions;
using MathForge.Noises.Abstractions.Scalar;
using MathForge.Noises.Fractal;
using MathForge.Noises.Fractal.Enums;
using MathForge.Noises.Fractal.Options;
using MathForge.Noises.Spectral.Options;
using MathForge.Numerics.Constants;
using MathForge.Random.Generators;

namespace MathForge.Noises.Spectral;

public sealed class PinkNoise<T> : INoise1D<T>, INoise2D<T>, INoise3D<T>, INoise4D<T>
    where T : IFloatingPointIeee754<T>
{
    private readonly FractalNoise<T> _fractal;

    public PinkNoise(PinkNoiseOptions<T>? options = null)
    {
        options ??= new();

        var white = new WhiteNoise<T>(new WhiteNoiseOptions<T> { Seed = options.ResolveSeed(), });
        var fracOptions = new FractalNoiseOptions<T>
        {
            Octaves = options.Octaves,
            Persistence = T.One,
            Lacunarity = Numbers<T>.Two,
            Type = FractalType.FBM,

            Scale = options.Scale,
            Offset = options.Offset,
            Amplitude = options.Amplitude,
            Bias = options.Bias,
            Power = options.Power,

            NormalizeAmplitude = true,
            Normalize01 = options.Normalize01,
            Clamp01 = options.Clamp01,
            Invert = options.Invert 
        };

        _fractal = new FractalNoise<T>(white, fracOptions);
    }

    public T Sample(T x) => _fractal.Sample(x);

    public T Sample(T x, T y) => _fractal.Sample(x, y);

    public T Sample(T x, T y, T z) => _fractal.Sample(x, y, z);

    public T Sample(T x, T y, T z, T w) => _fractal.Sample(x, y, z, w);
}