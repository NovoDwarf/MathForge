using MathForge.Geometry.Clipping.Lines;
using MathForge.Geometry.Primitives;
using Xunit;

namespace MathForge.Tests.Mathematics.Geometry.Clipping.Lines;

public class CyrusBeckClipper_VectorCompatibility_Tests
{
    [Fact]
    public void Clip_ClipsSegment_WhenUsingGenericHalfPlanes()
    {
        var clipper = new CyrusBeckClipper<double>(new Rect2<double>(0, 0, 4, 4));
        var segment = new Segment2<double>(-2, 2, 6, 2);

        var success = clipper.TryClip(segment, out var clipped);

        Assert.True(success);
        Assert.Equal(new Point2<double>(0, 2), clipped.Start);
        Assert.Equal(new Point2<double>(4, 2), clipped.End);
    }
}
