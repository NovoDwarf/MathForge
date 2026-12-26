using MathForge.Fields.Connectivity;
using Xunit;

namespace MathForge.Tests.Mathematics.Fields.Connectivity;

public sealed class GridDistance_Transform_Tests
{
    [Fact]
    public void Fill_AgreesWithNearestSourceAndPreservesTrailingBuffer()
    {
        var random = new Random(531);
      
        for (var trial = 0; trial < 128; trial++)
        {
            var width = random.Next(1, 13);
            var height = random.Next(1, 13);
            var limit = trial % 9;
            var sources = new HashSet<(int X, int Y)>();
            for (var index = 0; index < trial % 11; index++)
                sources.Add((random.Next(width), random.Next(height)));

            var actual = new int[width * height + 1];
            actual[^1] = -1;

            GridDistance.Fill(actual, width, height, limit, sources, static (state, x, y) => state.Contains((x, y)));

            for (var y = 0; y < height; y++)
            for (var x = 0; x < width; x++)
            {
                var expected = limit + 1;
                foreach (var (sourceX, sourceY) in sources)
                    expected = Math.Min(expected, Math.Abs(sourceX - x) + Math.Abs(sourceY - y));

                Assert.Equal(expected, actual[y * width + x]);
            }

            Assert.Equal(-1, actual[^1]);
        }
    }

    [Fact]
    public void Fill_DoesNotWrapBetweenRows()
    {
        var actual = new int[6];

        GridDistance.Fill(actual, 3, 2, 1, (2, 0), static (source, x, y) => source == (x, y));

        Assert.Equal(new[] { 2, 1, 0, 2, 2, 1 }, actual);
    }

    [Fact]
    public void Fill_HandlesEmptyDimensionsAndRejectsUnrepresentableSentinel()
    {
        var actual = new[] { -1 };

        GridDistance.Fill(actual, 0, 2, 8, 0, static (_, _, _) => throw new InvalidOperationException());

        Assert.Equal(new[] { -1 }, actual);
        Assert.Throws<ArgumentOutOfRangeException>(() => GridDistance.Fill(actual, 1, 1, int.MaxValue, 0, static (_, _, _) => false));
        Assert.Throws<OverflowException>(() => GridDistance.Fill(actual, int.MaxValue, 2, 8, 0, static (_, _, _) => false));
        Assert.Throws<ArgumentOutOfRangeException>(() => GridDistance.Fill(actual, 2, 1, 8, 0, static (_, _, _) => false));
    }
}
