using MathForge.Random.Abstractions;
using MathForge.Random.Generators.Squares;
using MathForge.Tests.Random.Utilities;
using Xunit;

namespace MathForge.Tests.Random.Generators.Squares;

public sealed class Squares32_Advancing_Tests() : Counter_Advancing_Tests<ulong>(1)
{
    private const ulong SquaresKey = 0x1234567887654321UL;

    protected override ICounterBasedRandom<ulong> Create(ulong counter) => new Squares32(SquaresKey, counter);

    protected override ulong Next(IRandom random) => random.NextUInt32();

    [Fact]
    public void Advance_ShouldPreserveSequence_WhenCalledWithZeroThroughAlias()
    {
        ICounterBasedRandom generator = new Squares32(42UL);
        IAdvanceableRandom advanceable = generator;
        var expected = new Squares32(42UL);

        advanceable.Advance(0);

        Assert.Equal(expected.NextUInt32(), generator.NextUInt32());
    }
}
