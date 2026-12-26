using System.Numerics;
using System.Runtime.CompilerServices;
using MathForge.Geometry.Primitives;
using MathForge.Numerics;

namespace MathForge.Graphics.Rasterization.Lines;

/// <summary>Rasterizes line segments using Wu-style fractional pixel coverage.</summary>
/// <typeparam name="TInput">Numeric type of the input coordinates.</typeparam>
/// <typeparam name="TCoordinate">Integer grid coordinate type.</typeparam>
/// <typeparam name="TCoverage">Floating-point type used for pixel coverage.</typeparam>
public sealed class WuLineRasterizer<TInput, TCoordinate, TCoverage> : ILineRasterizer<TInput, TCoordinate, TCoverage>
    where TInput : IFloatingPoint<TInput>
    where TCoordinate : IBinaryInteger<TCoordinate>
    where TCoverage : IFloatingPoint<TCoverage>
{
    /// <summary>Produces the raster samples covered by the specified primitive.</summary>
    public IEnumerable<RasterPixel<TCoordinate, TCoverage>> Rasterize(Point2<TInput> start, Point2<TInput> end)
    {
        var x0 = start.X;
        var y0 = start.Y;
        var x1 = end.X;
        var y1 = end.Y;

        if (NumericUtils.AreEqual(x0, x1) && NumericUtils.AreEqual(y0, y1))
        {
            yield return CreatePixel(Round(x0), Round(y0), TInput.One, false);
            yield break;
        }

        var steep = NumericUtils.GreaterThan(TInput.Abs(y1 - y0), TInput.Abs(x1 - x0));

        if (steep)
        {
            (x0, y0) = (y0, x0);
            (x1, y1) = (y1, x1);
        }

        if (NumericUtils.GreaterThan(x0, x1))
        {
            (x0, x1) = (x1, x0);
            (y0, y1) = (y1, y0);
        }

        var dx = x1 - x0;
        var dy = y1 - y0;
        var gradient = dy / dx;

        var half = TInput.One / (TInput.One + TInput.One);

        var xEnd1 = Round(x0);
        var yEnd1 = y0 + gradient * (xEnd1 - x0);
        var xGap1 = TInput.One - FractionalPart(x0 + half);

        var xEnd2 = Round(x1);
        var yEnd2 = y1 + gradient * (xEnd2 - x1);
        var xGap2 = FractionalPart(x1 + half);

        var first = long.CreateChecked(xEnd1);
        var last = long.CreateChecked(xEnd2);

        if (first == last)
        {
            var y = y0 + dy * half;
            var coverage = TInput.Clamp(dx, TInput.Zero, TInput.One);

            foreach (var pixel in CreatePair(xEnd1, y, coverage, steep))
                yield return pixel;

            yield break;
        }

        foreach (var pixel in CreatePair(xEnd1, yEnd1, xGap1, steep))
            yield return pixel;

        var intery = yEnd1 + gradient;

        for (var x = first + 1; x < last; x++)
        {
            foreach (var pixel in CreatePair(TInput.CreateChecked(x), intery, TInput.One, steep))
                yield return pixel;

            intery += gradient;
        }

        foreach (var pixel in CreatePair(xEnd2, yEnd2, xGap2, steep))
            yield return pixel;
    }

    private static IEnumerable<RasterPixel<TCoordinate, TCoverage>> CreatePair(TInput x, TInput y, TInput coverage, bool steep)
    {
        var floor = TInput.Floor(y);
        var fraction = y - floor;

        var lower = (TInput.One - fraction) * coverage;
        var upper = fraction * coverage;

        if (NumericUtils.GreaterThan(lower, TInput.Zero))
            yield return CreatePixel(x, floor, lower, steep);

        if (NumericUtils.GreaterThan(upper, TInput.Zero))
            yield return CreatePixel(x, floor + TInput.One, upper, steep);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static RasterPixel<TCoordinate, TCoverage> CreatePixel(TInput x, TInput y, TInput coverage, bool steep)
    {
        if (steep)
            (x, y) = (y, x);

        return new RasterPixel<TCoordinate, TCoverage>(TCoordinate.CreateChecked(x), TCoordinate.CreateChecked(y), TCoverage.CreateChecked(coverage));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static TInput FractionalPart(TInput value)
        => value - TInput.Floor(value);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static TInput Round(TInput value)
        => TInput.Floor(value + TInput.One / (TInput.One + TInput.One));
}