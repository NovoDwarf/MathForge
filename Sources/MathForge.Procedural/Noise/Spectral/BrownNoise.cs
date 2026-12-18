using System.Numerics;
using MathForge.Noise.Abstractions.Scalar;
using MathForge.Noise.Fractal;
using MathForge.Noise.Gradient.Perlin;
using MathForge.Numerics.Constants;

namespace MathForge.Noise.Spectral;
public sealed class BrownNoise<T> : INoise1D<T>, INoise2D<T>, INoise3D<T>, INoise4D<T>
    where T : IFloatingPointIeee754<T>
{
    private readonly FractalNoise<T> _fractal;

    public BrownNoise(BrownNoiseOptions<T>? options = null)
    {
        options ??= new();

        var perlin = new PerlinNoise<T>(new PerlinNoiseOptions<T> { Seed = options.ResolveSeed(), });

        _fractal = new FractalNoise<T>(perlin,
            new FractalNoiseOptions<T>
            {
                Octaves = options.Octaves,
                Persistence = Roots<T>.InverseSquareTwo,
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
            });
    }

    public T Sample(T x) 
        => _fractal.Sample(x);

    public T Sample(T x, T y) 
        => _fractal.Sample(x, y);

    public T Sample(T x, T y, T z) 
        => _fractal.Sample(x, y, z);

    public T Sample(T x, T y, T z, T w) 
        => _fractal.Sample(x, y, z, w);
}