using System.Numerics;
using MathForge.Optimization.Integer;
using Xunit;

namespace MathForge.Tests.Optimization.Integer;

public sealed class BoundedIntegerSearch_Search_Tests
{
    [Fact]
    public void Maximize_BeatsGreedyChoiceAndReportsIncompleteSearch()
    {
        static bool Feasible(ReadOnlySpan<int> counts) => 3 * counts[0] + 2 * counts[1] <= 4;
        int[] bounds = [1, 2];
        BigInteger[] profits = [5, 4];

        var optimal = BoundedIntegerSearch.Maximize(bounds, profits, Feasible);
        var limited = BoundedIntegerSearch.Maximize(bounds, profits, Feasible, 1);

        Assert.True(optimal.IsOptimal);
        Assert.Equal(new[] { 0, 2 }, optimal.Counts);
        Assert.Equal(new BigInteger(8), optimal.Value);
        Assert.False(limited.IsOptimal);
        Assert.True(Feasible(limited.Counts));
    }

    [Fact]
    public void Maximize_MatchesExhaustiveSearchWithSignedProfits()
    {
        var random = new System.Random(481);
        for (var trial = 0; trial < 60; trial++)
        {
                int[] bounds = [random.Next(1, 5), random.Next(1, 5), random.Next(1, 5)];
            BigInteger[] profits = [random.Next(-3, 10), random.Next(-3, 10), random.Next(-3, 10)];
            var capacity = random.Next(0, 15);
            bool Feasible(ReadOnlySpan<int> counts) => 2 * counts[0] + 3 * counts[1] + counts[2] <= capacity;
            var expected = BigInteger.Zero;

            for (var x = 0; x <= bounds[0]; x++)
            for (var y = 0; y <= bounds[1]; y++)
            for (var z = 0; z <= bounds[2]; z++)
            {
                if (2 * x + 3 * y + z <= capacity)
                    expected = BigInteger.Max(expected, profits[0] * x + profits[1] * y + profits[2] * z);
            }

                var actual = BoundedIntegerSearch.Maximize(bounds, profits, Feasible);

                Assert.True(actual.IsOptimal);
            Assert.True(Feasible(actual.Counts));
            Assert.Equal(expected, actual.Value);
        }
    }

    [Fact]
    public void Maximize_HandlesEmptySearchAndRejectsInvalidBounds()
    {
        static bool Feasible(ReadOnlySpan<int> _) => true;

        var result = BoundedIntegerSearch.Maximize([], [], Feasible);

        Assert.True(result.IsOptimal);
        Assert.Empty(result.Counts);
        Assert.Equal(BigInteger.Zero, result.Value);
        Assert.Throws<ArgumentException>(() => BoundedIntegerSearch.Maximize([-1], [1], Feasible));
        Assert.Throws<ArgumentException>(() => BoundedIntegerSearch.Maximize([1], [], Feasible));
        Assert.Throws<ArgumentException>(() => BoundedIntegerSearch.Maximize([1], [1], static _ => false));
    }
}
