using System.Numerics;
using MathForge.Noise.Abstractions.Scalar;
using MathForge.Noise.Fractal;
using MathForge.Numerics.Constants;

namespace MathForge.Noise.Spectral;

/// <summary>Combines noise layers across multiple frequency scales.</summary>
/// <typeparam name="T">Numeric representation of sampling coordinates and values.</typeparam>
public sealed class PinkNoise<T> : INoise1D<T>, INoise2D<T>, INoise3D<T>, INoise4D<T>
    where T : IFloatingPointIeee754<T>
{
    private readonly FractalNoise<T> _fractal;

    /// <summary>Configures pink noise with the supplied settings or the default options.</summary>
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

    /// <summary>Evaluates the noise field at the supplied 1D coordinates.</summary>
    public T Sample(T x) 
        => _fractal.Sample(x);

    /// <summary>Evaluates the noise field at the supplied 2D coordinates.</summary>
    public T Sample(T x, T y) 
        => _fractal.Sample(x, y);

    /// <summary>Evaluates the noise field at the supplied 3D coordinates.</summary>
    public T Sample(T x, T y, T z) 
        => _fractal.Sample(x, y, z);

    /// <summary>Evaluates the noise field at the supplied 4D coordinates.</summary>
    public T Sample(T x, T y, T z, T w) 
        => _fractal.Sample(x, y, z, w);
}