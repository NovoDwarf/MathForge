using MathForge.Random.Abstractions;
using MathForge.Random.Generators.Xorshift;
using Xunit;

namespace MathForge.Tests.Random.Generators.Xorshift;

public sealed class Xorshift1024StarPhi_Jumping_Tests
{
    [Fact]
    public void Jump_ShouldProduceSameOutput_WhenSeedIsEqual()
    {
        IJumpableRandom first = new Xorshift1024StarPhi(42);
        IJumpableRandom second = new Xorshift1024StarPhi(42);

        first.Jump();
        second.Jump();

        Assert.Equal(first.NextUInt64(), second.NextUInt64());
    }
}
