using MathForge.Hashing.Functions;

namespace MathForge.Tests.Hashing.Functions.SplitMix;

public sealed class SplitMix32Hash_Tests
{
    [Theory]
    [InlineData(0, 0u)]
    [InlineData(1, 0x05u)]
    [InlineData(2, 0x0605u)]
    [InlineData(3, 0x070605u)]
    public void HashCombinesLittleEndianBlocksAndTail(int remaining, uint tail)
    {
        ReadOnlySpan<byte> bytes = [1, 2, 3, 4, 5, 6, 7];
        var hash = SplitMix32Hash.Instance;
        
        var length = 4 + remaining;
        var seed = hash.Hash(0x9E3779B9u + (uint)length);
        var expected = hash.Combine(seed, 0x04030201u);
        
        if (remaining > 0)
            expected = hash.Combine(expected, tail);

        Assert.Equal(expected, hash.Hash(bytes[..length]));
    }

    [Fact]
    public void EmptyInput_UsesOnlyTheLengthSeed()
    {
        var hash = SplitMix32Hash.Instance;
        
        Assert.Equal(hash.Hash(0x9E3779B9u), hash.Hash(ReadOnlySpan<byte>.Empty));
    }
}
