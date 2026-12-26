using MathForge.Fractals.Geometric;
using MathForge.Geometry.Primitives;
using MathForge.LinearAlgebra.Vectors;

namespace MathForge.Tests.Procedural;

public sealed class KochCurve_Generation_Tests
{
    [Fact]
    public void KochCurve_ProducesConnectedSegmentsAndRotatedPeak_WhenIteratedOnce()
    {
        var start = new Point2<double>(0, 0);
        var end = new Point2<double>(3, 0);
        var segments = KochCurve.Default.Generate(start, end, 1);

        Assert.Equal(4, segments.Count);
        Assert.Equal(start, segments[0].A);
        Assert.Equal(end, segments[^1].B);
        Assert.Equal(new Point2<double>(1, 0), segments[0].B);
        Assert.Equal(1.5, segments[1].B.X, 6);
        Assert.Equal(Math.Sqrt(3) / 2, segments[1].B.Y, 6);
        Assert.Equal(new Point2<double>(2, 0), segments[2].B);
        for (var i = 1; i < segments.Count; i++)
            Assert.Equal(segments[i - 1].B, segments[i].A);
    }

    [Fact]
    public void KochCurve_SubdividesToScreenThreshold_WhenDrawingAdaptively()
    {
        var segments = new List<(Float2 A, Float2 B)>();
        KochCurve.Default.DrawAdaptive(new Float2(0f, 0f), new Float2(3f, 0f),
            point => point, 1.1f, (a, b) => segments.Add((a, b)));

        Assert.Equal(4, segments.Count);
        Assert.All(segments, segment => Assert.True(Float2.Distance(segment.A, segment.B) <= 1.1f));
    }
}
