using MathForge.Numerics.Transforms;
using Xunit;

namespace MathForge.Tests.Mathematics.Numerics.Transforms;

public sealed class RangeSelection_Falloff_Tests
{
    [Fact]
    public void RangeSelection_RemainsSmoothOnBothSides_WhenFalloffIsSmallAndPositive()
    {
        const float minimum = 1e-6f;
        const float maximum = 2e-6f;
        const float falloff = 1e-6f;

        var outsideLeft = RangeSelection.Evaluate(0f, minimum, maximum, falloff);
        var halfwayLeft = RangeSelection.Evaluate(0.5e-6f, minimum, maximum, falloff);
        var left = RangeSelection.Evaluate(minimum, minimum, maximum, falloff);
        var right = RangeSelection.Evaluate(maximum, minimum, maximum, falloff);
        var halfwayRight = RangeSelection.Evaluate(2.5e-6f, minimum, maximum, falloff);

        Assert.Equal(0f, outsideLeft);
        Assert.Equal(0.5f, halfwayLeft, 6);
        Assert.Equal(1f, left);
        Assert.Equal(1f, right);
        Assert.Equal(0.5f, halfwayRight, 6);
    }

    [Fact]
    public void RangeSelection_IncludesBoundaries_WhenRangeIsSingletonOrFalloffIsZero()
    {
        const float point = 1f;

        var singleton = RangeSelection.Evaluate(point, point, point, 1e-6f);
        var inclusive = RangeSelection.Evaluate(point, point, 2f, 0f);
        var outside = RangeSelection.Evaluate(float.BitDecrement(point), point, 2f, 0f);

        Assert.Equal(1f, singleton);
        Assert.Equal(1f, inclusive);
        Assert.Equal(0f, outside);
    }
}
