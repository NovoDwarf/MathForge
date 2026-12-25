using MathForge.Random.Abstractions;
using MathForge.Random.Generators.Xoroshiro;
using Xunit;

namespace MathForge.Tests.Random.Generators.Xoroshiro;

public sealed class Xoroshiro1024StarStar_Jumping_Tests
{
    [Fact]
    public void Jump_ShouldCommuteWithLongJump_WhenSeedIsEqual()
    {
        ILongJumpableRandom first = new Xoroshiro1024StarStar(42);
        ILongJumpableRandom second = new Xoroshiro1024StarStar(42);

        first.Jump();
        first.LongJump();
        second.LongJump();
        second.Jump();

        for (var index = 0; index < 8; index++)
            Assert.Equal(first.NextUInt64(), second.NextUInt64());
    }

    [Fact]
    public void LongJump_ShouldChangeFirstOutput_WhenSeedIsEqual()
    {
        var initial = new Xoroshiro1024StarStar(42);
        ILongJumpableRandom jumped = new Xoroshiro1024StarStar(42);

        jumped.LongJump();

        Assert.NotEqual(initial.NextUInt64(), jumped.NextUInt64());
    }
}
