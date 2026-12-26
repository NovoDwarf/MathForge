using MathForge.Hashing.Functions;

namespace MathForge.Tests.Hashing.Functions.SplitMix;

public sealed class SplitMix32Hash_References_Tests
{
    [Theory]
    [InlineData(0, 0u)]
    [InlineData(1, 0x05u)]
    [InlineData(2, 0x0605u)]
    [InlineData(3, 0x070605u)]
    public void Hash_CombinesLittleEndianBlocksAndTail_WhenInputContainsOneBlockAndOptionalTail(int remaining, uint tail)
    {
        ReadOnlySpan<byte> bytes = [1, 2, 3, 4, 5, 6, 7];
        var hash = SplitMix32Hash.Instance;

        var length = 4 + remaining;
        var seed = hash.Hash(0x9E3779B9u + (uint)length);
        var expected = hash.Combine(seed, 0x04030201u);

        if (remaining > 0)
            expected = hash.Combine(expected, tail);

        var actual = hash.Hash(bytes[..length]);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Hash_UsesOnlyLengthSeed_WhenInputIsEmpty()
    {
        var hash = SplitMix32Hash.Instance;

        var expected = hash.Hash(0x9E3779B9u);
        var actual = hash.Hash(ReadOnlySpan<byte>.Empty);

        Assert.Equal(expected, actual);
    }
}
