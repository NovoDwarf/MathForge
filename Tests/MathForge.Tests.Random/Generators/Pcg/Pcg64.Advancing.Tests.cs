using MathForge.Random.Abstractions;
using MathForge.Random.Generators.Pcg;
using Xunit;

namespace MathForge.Tests.Random.Generators.Pcg;

public sealed class Pcg64_Advancing_Tests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(17)]
    [InlineData(1000)]
    public void Advance_ShouldMatchSequentialGeneration_AfterTwoOutputs(ulong steps)
    {
        var expected = new Pcg64(42);
        IAdvanceableRandom<UInt128> actual = new Pcg64(42);

        for (ulong index = 0; index < steps + 2; index++)
            expected.NextUInt64();

        actual.NextUInt64();
        actual.NextUInt64();
        actual.Advance(steps);

        for (var index = 0; index < 8; index++)
            Assert.Equal(expected.NextUInt64(), actual.NextUInt64());
    }

    [Fact]
    public void Advance_ShouldBeAdditive_WhenDistanceIsLarge()
    {
        UInt128 distance = 1UL << 63;
        IAdvanceableRandom<UInt128> first = new Pcg64(42);
        IAdvanceableRandom<UInt128> second = new Pcg64(42);

        first.Advance(distance);
        first.Advance(7);
        second.Advance(distance + 7);

        for (var index = 0; index < 8; index++)
            Assert.Equal(first.NextUInt64(), second.NextUInt64());
    }
}
