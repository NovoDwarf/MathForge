using System.Numerics;
using MathForge.Noises.Abstractions;
using MathForge.Noises.Abstractions.Scalar;
using MathForge.Noises.Infrastructure;
using MathForge.Noises.Spectral.Options;
using MathForge.Numerics.Constants;

namespace MathForge.Noises.Spectral;

public sealed class VioletNoise<T> : INoise1D<T>, INoise2D<T>, INoise3D<T>, INoise4D<T>
    where T : IFloatingPointIeee754<T>
{
    private readonly VioletNoiseOptions<T> _options;
    private readonly WhiteNoise<T> _white;

    public VioletNoise(VioletNoiseOptions<T>? options = null)
    {
        _options = options ?? new();
        _white = new WhiteNoise<T>(new WhiteNoiseOptions<T> { Seed = _options.ResolveSeed(), });
    }

    public T Sample(T x)
    {
        x = Coordinate(x, _options.Offset.X);

        var center = _white.Sample(x);
        var dx = center - _white.Sample(x - T.One);

        return Output(dx / Numbers<T>.Two);
    }

    public T Sample(T x, T y)
    {
        x = Coordinate(x, _options.Offset.X);
        y = Coordinate(y, _options.Offset.Y);

        var center = _white.Sample(x, y);

        var dx = center - _white.Sample(x - T.One, y);
        var dy = center - _white.Sample(x, y - T.One);

        return Output((dx + dy) / Numbers<T>.Four);
    }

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