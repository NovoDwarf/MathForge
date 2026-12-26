using System.Numerics;
using MathForge.Noise.Abstractions.Scalar;
using MathForge.Noise.Infrastructure;
using MathForge.Numerics.Constants;

namespace MathForge.Noise.Spectral;

/// <summary>Combines octaves with an emphasis on higher frequencies.</summary>
/// <typeparam name="T">Numeric representation of sampling coordinates and values.</typeparam>
public sealed class VioletNoise<T> : INoise1D<T>, INoise2D<T>, INoise3D<T>, INoise4D<T>
    where T : IFloatingPointIeee754<T>
{
    private readonly VioletNoiseOptions<T> _options;
    private readonly WhiteNoise<T> _white;

    /// <summary>Configures violet noise with the supplied settings or the default options.</summary>
    public VioletNoise(VioletNoiseOptions<T>? options = null)
    {
        _options = options ?? new();
        _white = new WhiteNoise<T>(new WhiteNoiseOptions<T> { Seed = _options.ResolveSeed(), });
    }

    /// <summary>Evaluates the noise field at the supplied 1D coordinates.</summary>
    public T Sample(T x)
    {
        x = Coordinate(x, _options.Offset.X);

        var center = _white.Sample(x);
        var dx = center - _white.Sample(x - T.One);

        return Output(dx / Numbers<T>.Two);
    }

    /// <summary>Evaluates the noise field at the supplied 2D coordinates.</summary>
    public T Sample(T x, T y)
    {
        x = Coordinate(x, _options.Offset.X);
        y = Coordinate(y, _options.Offset.Y);

        var center = _white.Sample(x, y);

        var dx = center - _white.Sample(x - T.One, y);
        var dy = center - _white.Sample(x, y - T.One);

        return Output((dx + dy) / Numbers<T>.Four);
    }

    /// <summary>Evaluates the noise field at the supplied 3D coordinates.</summary>
    public T Sample(T x, T y, T z)
    {
        x = Coordinate(x, _options.Offset.X);
        y = Coordinate(y, _options.Offset.Y);
        z = Coordinate(z, _options.Offset.Z);

        var center = _white.Sample(x, y, z);

        var dx = center - _white.Sample(x - T.One, y, z);
        var dy = center - _white.Sample(x, y - T.One, z);
        var dz = center - _white.Sample(x, y, z - T.One);

        return Output((dx + dy + dz) / Numbers<T>.Six);
    }

    /// <summary>Evaluates the noise field at the supplied 4D coordinates.</summary>
    public T Sample(T x, T y, T z, T w)
    {
        x = Coordinate(x, _options.Offset.X);
        y = Coordinate(y, _options.Offset.Y);
        z = Coordinate(z, _options.Offset.Z);
        w = Coordinate(w, _options.Offset.W);

        var center = _white.Sample(x, y, z, w);

        var dx = center - _white.Sample(x - T.One, y, z, w);
        var dy = center - _white.Sample(x, y - T.One, z, w);
        var dz = center - _white.Sample(x, y, z - T.One, w);
        var dw = center - _white.Sample(x, y, z, w - T.One);

        return Output((dx + dy + dz + dw) / Numbers<T>.Eight);
    }

    private T Coordinate(T value, T offset) => NoiseTransform<T>.Coordinate(value, _options.Scale, offset);

    private T Output(T value) => NoiseTransform<T>.Output(value, _options);
}