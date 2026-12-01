using MathForge.Geometry.Primitives;
using MathForge.Graphics.Drawings.Abstractions.Clippers;
using MathForge.Graphics.Drawings.Clippers;
using MathForge.LinearAlgebra.Vectors;
using Xunit;

namespace MathForge.Tests.Graphics;

public sealed class LineClipperTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void ClipsCrossingSegmentsAndPreservesTheirDirection(int algorithm)
    {
        var clipper = CreateClipper(algorithm);
        AssertClip(clipper, new(-5, 5), new(15, 5), new(0, 5), new(10, 5));
        AssertClip(clipper, new(15, 5), new(-5, 5), new(10, 5), new(0, 5));
        AssertClip(clipper, new(5, -5), new(5, 15), new(5, 0), new(5, 10));
        AssertClip(clipper, new(-5, -5), new(15, 15), new(0, 0), new(10, 10));
        AssertClip(clipper, new(2, 3), new(8, 7), new(2, 3), new(8, 7));
        AssertClip(clipper, new(5, 5), new(5, 5), new(5, 5), new(5, 5));
        AssertClip(clipper, new(-5, 0), new(15, 0), new(0, 0), new(10, 0));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void RejectsSegmentsOutsideTheRectangle(int algorithm)
    {
        var clipper = CreateClipper(algorithm);
        var horizontal = clipper.TryClip(new(new(-5, 11), new(15, 11)), out _);
        var vertical = clipper.TryClip(new(new(-1, 2), new(-1, 8)), out _);
        var point = clipper.TryClip(new(new(11, 5), new(11, 5)), out _);

        Assert.False(horizontal);
        Assert.False(vertical);
        Assert.False(point);
    }

    private static ILineClipper CreateClipper(int algorithm)
    {
        var rect = new Rect2(new Float2(0, 0), new Size2(10, 10));
        return algorithm switch
        {
            0 => new CohenSutherlandClipper(rect),
            1 => new CyrusBeckClipper(rect),
            2 => new LiangBarskyClipper(rect),
            _ => throw new ArgumentOutOfRangeException(nameof(algorithm))
        };
    }

    private static void AssertClip(ILineClipper clipper, Point2 start, Point2 end, Point2 expectedStart, Point2 expectedEnd)
    {
        var intersects = clipper.TryClip(new Segment2(start, end), out var clipped);

        Assert.True(intersects);
        Assert.Equal(expectedStart, clipped.Start);
        Assert.Equal(expectedEnd, clipped.End);
    }
}
