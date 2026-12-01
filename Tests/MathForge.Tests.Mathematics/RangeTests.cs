using MathForge.LinearAlgebra.Vectors;
using Range = MathForge.LinearAlgebra.Vectors.Range;

namespace MathForge.Tests.Mathematics;

public sealed class RangeTests
{
    [Fact]
    public void Clamp_ReturnsIncludedValuesAndEndpoints()
    {
        var range = Range.New(1d, 3, BoundType.Inclusive, BoundType.Inclusive);
        var below = range.Clamp(-10);
        var inside = range.Clamp(2);
        var above = range.Clamp(10);

        Assert.Equal(1, below);
        Assert.Equal(2, inside);
        Assert.Equal(3, above);
        Assert.Throws<InvalidOperationException>(() => Range<double>.Empty.Clamp(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => range.Clamp(double.NaN));
    }

    [Fact]
    public void Clamp_RejectsExcludedEndpointsButAcceptsInterior()
    {
        var range = Range.New(1, 3);
        var inside = range.Clamp(2);
       
        Action clampExcludedStart = () => range.Clamp(1);
        Action clampAboveRange = () => range.Clamp(4);

        Assert.Equal(2, inside);
        Assert.Throws<InvalidOperationException>(clampExcludedStart);
        Assert.Throws<InvalidOperationException>(clampAboveRange);
    }

    [Theory]
    [InlineData(BoundType.Inclusive, BoundType.Inclusive, true)]
    [InlineData(BoundType.Exclusive, BoundType.Inclusive, false)]
    [InlineData(BoundType.Inclusive, BoundType.Exclusive, false)]
    [InlineData(BoundType.Exclusive, BoundType.Exclusive, false)]
    public void Intersection_RespectsTouchingEndpointTypes(BoundType end, BoundType start, bool intersects)
    {
        var left = Range.New(0, 1, BoundType.Inclusive, end);
        var right = Range.New(1, 2, start);
        var leftIntersects = left.Intersects(right);
        var rightIntersects = right.Intersects(left);
        var intersectionContainsEndpoint = left.Intersection(right).Contains(1);

        Assert.Equal(intersects, leftIntersects);
        Assert.Equal(intersects, rightIntersects);
        Assert.Equal(intersects, intersectionContainsEndpoint);
    }

    [Fact]
    public void Intersection_HandlesOverlapDisjointAndEmptyRanges()
    {
        var left = Range.New(0, 4, BoundType.Exclusive, BoundType.Inclusive);
        var intersection = left.Intersection(Range.New(1, 5, BoundType.Exclusive, BoundType.Inclusive));
        Assert.Equal(1, intersection.Start);
        Assert.Equal(4, intersection.End);
        Assert.Equal(BoundType.Exclusive, intersection.StartType);
        Assert.Equal(BoundType.Inclusive, intersection.EndType);
        Assert.True(left.Intersection(Range.New(5, 7)).IsEmpty);
        Assert.True(left.Intersection(Range<double>.Empty).IsEmpty);
    }

    [Fact]
    public void Union_MergesConnectedRangesAndPreservesRealGaps()
    {
        var left = Range.New(0, 1, BoundType.Inclusive);
        var connected = Range.New(1, 2, BoundType.Inclusive, BoundType.Inclusive);
        var merged = Assert.Single(left.Union(connected));
        
        Assert.Equal(0, merged.Start);
        Assert.Equal(2, merged.End);
        Assert.True(merged.Contains(1));
        Assert.Equal(2, left.Union(Range.New(1, 2)).Length);
      
        var separate = Range.New(5, 6).Union(left);
       
        Assert.Equal(0, separate[0].Start);
        Assert.Equal(5, separate[1].Start);
    }

    [Fact]
    public void Union_HandlesEmptyAndMatchingBounds()
    {
        Assert.Empty(Range<double>.Empty.Union(Range<double>.Empty));
        Assert.Single(Range<double>.Empty.Union(Range.New(1, 2)));
       
        var open = Range.New(1, 2);
        var closed = Range.New(1, 2, BoundType.Inclusive, BoundType.Inclusive);
        var merged = Assert.Single(open.Union(closed));
      
        Assert.True(merged.Contains(1));
        Assert.True(merged.Contains(2));
    }

    [Fact]
    public void GenericOperations_PreserveExistingSignaturesAndRejectLossyConversion()
    {
        var integers = new Range<int>(1, 3);
        
        Assert.True(integers.Intersects(Range.New(2d, 4)));
        Assert.Equal(2.0, integers.Intersection(Range.New(2d, 4)).Start);
        Assert.Single(integers.Union(Range.New(2d, 4)));
        Assert.Single(Range.New(double.MaxValue, double.MaxValue).Union(new Range<int>(0, 2)));
        Assert.Throws<InvalidOperationException>(() => Range.New(0.5, 1.5).Intersection(new Range<int>(0, 2)));
        Assert.Throws<OverflowException>(() => Range.New(0, double.MaxValue).Union(new Range<int>(0, 2)));
    }
}
