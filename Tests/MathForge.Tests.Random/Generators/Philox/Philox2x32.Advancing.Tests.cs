using MathForge.Random.Abstractions;
using MathForge.Random.Generators.Philox;
using MathForge.Tests.Random.Utilities;
using Xunit;

namespace MathForge.Tests.Random.Generators.Philox;

public sealed class Philox2x32_Advancing_Tests() : Counter_Advancing_Tests<ulong>(2)
{
    protected override ICounterBasedRandom<ulong> Create(ulong counter) => new Philox2x32(42, counter);

    protected override ulong Next(IRandom random) => random.NextUInt32();

    [Fact]
    public void Advance_ShouldPreserveSequence_WhenCalledWithZeroThroughAlias()
    {
        ICounterBasedRandom generator = new Philox2x32(42);
        IAdvanceableRandom advanceable = generator;
        var expected = new Philox2x32(42);

        advanceable.Advance(0);

        Assert.Equal(expected.NextUInt32(), generator.NextUInt32());
    }
}
