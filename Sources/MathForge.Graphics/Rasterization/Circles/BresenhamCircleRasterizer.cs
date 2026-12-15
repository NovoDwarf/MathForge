using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Geometry.Primitives;
using MathForge.Graphics.Colors;
using MathForge.Graphics.Drawings.Abstractions.Rasterizers;
using MathForge.Numerics.Exceptions;

namespace MathForge.Graphics.Drawings.Circles;

public sealed class BresenhamCircleRasterizer<TInput, TCoordinate, TCoverage> : ICircleRasterizer<TInput, TCoordinate, TCoverage>
    where TInput : IFloatingPoint<TInput>
    where TCoordinate : IBinaryInteger<TCoordinate>, ISignedNumber<TCoordinate>
    where TCoverage : IFloatingPoint<TCoverage>
{
    private BresenhamCircleRasterizer() { }

    public static BresenhamCircleRasterizer<TInput, TCoordinate, TCoverage> Default { get; } = new();
    
    public IEnumerable<RasterPixel<TCoordinate, TCoverage>> Rasterize(Point2<TInput> center, TInput radius)
    {
        MathArgumentException.ThrowIfNotFinite(radius);
        MathArgumentException.ThrowIfNegativeOrZero(radius);
        
        var cx = TCoordinate.CreateChecked(TInput.Round(center.X));
        var cy = TCoordinate.CreateChecked(TInput.Round(center.Y));
        var r = TCoordinate.CreateChecked(TInput.Round(radius));

        var zero = TCoordinate.Zero;
        var one = TCoordinate.One;
        var two = TCoordinate.CreateChecked(2);
        var three = TCoordinate.CreateChecked(3);
        var five = TCoordinate.CreateChecked(5);

        var x = zero;
        var y = r;
        var error = one - r;

        while (x <= y)
        {
            foreach (var pixel in Plot8(cx, cy, x, y))
                yield return pixel;

            if (error < zero)
            {
                error = checked(error + two * x + three);
            }
            else
            {
                error = checked(error + two * (x - y) + five);
                y--;
            }

            x++;
        }
    }

    private static IEnumerable<RasterPixel<TCoordinate, TCoverage>> Plot8(TCoordinate cx, TCoordinate cy, TCoordinate x, TCoordinate y)
    {
        var zero = TCoordinate.Zero;

        yield return CreatePixel(cx + x, cy + y);

        if (x != zero)
            yield return CreatePixel(cx - x, cy + y);

        if (y != zero)
            yield return CreatePixel(cx + x, cy - y);

        if (x != zero && y != zero)
            yield return CreatePixel(cx - x, cy - y);

        if (x == y)
            yield break;

        yield return CreatePixel(cx + y, cy + x);

        if (y != zero)
            yield return CreatePixel(cx - y, cy + x);

        if (x != zero)
            yield return CreatePixel(cx + y, cy - x);

        if (x != zero && y != zero)
            yield return CreatePixel(cx - y, cy - x);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static RasterPixel<TCoordinate, TCoverage> CreatePixel(TCoordinate x, TCoordinate y)
        => new(x, y, TCoverage.One);
}