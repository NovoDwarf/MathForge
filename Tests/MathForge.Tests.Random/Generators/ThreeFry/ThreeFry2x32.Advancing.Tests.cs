using MathForge.Random.Abstractions;
using MathForge.Random.Generators.ThreeFry;
using MathForge.Tests.Random.Utilities;
using Xunit;

namespace MathForge.Tests.Random.Generators.ThreeFry;

public sealed class ThreeFry2x32_Advancing_Tests() : Counter_Advancing_Tests<ulong>(2)
{
    protected override ICounterBasedRandom<ulong> Create(ulong counter) => new ThreeFry2x32(42UL, counter);

    protected override ulong Next(IRandom random) => random.NextUInt32();

    [Fact]
    public void Advance_ShouldPreserveSequence_WhenCalledWithZeroThroughAlias()
    {
        ICounterBasedRandom generator = new ThreeFry2x32(42UL);
        IAdvanceableRandom advanceable = generator;
        var expected = new ThreeFry2x32(42UL);

        advanceable.Advance(0);

        Assert.Equal(expected.NextUInt32(), generator.NextUInt32());
    }
}
