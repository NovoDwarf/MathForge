using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Geometry.Primitives;
using MathForge.Numerics.Exceptions;

namespace MathForge.Graphics.Rasterization.Circles;

/// <summary>Rasterizes circles using Bresenham error accumulation.</summary>
/// <typeparam name="TInput">Numeric type of the input coordinates.</typeparam>
/// <typeparam name="TCoordinate">Integer grid coordinate type.</typeparam>
/// <typeparam name="TCoverage">Floating-point type used for pixel coverage.</typeparam>
public sealed class BresenhamCircleRasterizer<TInput, TCoordinate, TCoverage> : ICircleRasterizer<TInput, TCoordinate, TCoverage>
    where TInput : IFloatingPoint<TInput>
    where TCoordinate : IBinaryInteger<TCoordinate>, ISignedNumber<TCoordinate>
    where TCoverage : IFloatingPoint<TCoverage>
{
    private BresenhamCircleRasterizer() { }

    /// <summary>Gets the shared default implementation.</summary>
    public static BresenhamCircleRasterizer<TInput, TCoordinate, TCoverage> Default { get; } = new();
    
    /// <summary>Produces the raster samples covered by the specified primitive.</summary>
    public IEnumerable<RasterPixel<TCoordinate, TCoverage>> Rasterize(Point2<TInput> center, TInput radius)
    {
        MathGuard.ThrowIfNotFinite(radius);
        MathGuard.ThrowIfNegativeOrZero(radius);
        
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