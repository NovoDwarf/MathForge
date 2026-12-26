using System.Numerics;
using MathForge.Random.Abstractions;
using Xunit;

namespace MathForge.Tests.Random.Utilities;

public abstract class Counter_Advancing_Tests<T>(int blockSize)
    where T : struct, IBinaryInteger<T>, IMinMaxValue<T>
{
    protected abstract ICounterBasedRandom<T> Create(T counter);

    protected abstract ulong Next(IRandom random);

    [Fact]
    public void BlockSize_MatchesSpecification_WhenGeneratorIsCreated()
    {
        var generator = Create(T.Zero);
        using var disposable = generator as IDisposable;

        var actual = generator.BlockSize;

        Assert.Equal(blockSize, actual);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Advance_ShouldMatchSequentialGeneration_AtEveryBlockOffset(bool startAtMaximum)
    {
        var counter = startAtMaximum ? T.MaxValue : T.Zero;
        int[] distances = [0, 1, blockSize - 1, blockSize, blockSize + 1, 3 * blockSize + 1];

        for (var prefix = 0; prefix <= blockSize; prefix++)
        {
            foreach (var steps in distances)
            {
                var expected = Create(counter);
                var actual = Create(counter);
                using var expectedDisposable = expected as IDisposable;
                using var actualDisposable = actual as IDisposable;
                Skip(expected, prefix + steps);
                Skip(actual, prefix);

                actual.Advance(T.CreateChecked(steps));

                AssertSequenceEqual(expected, actual, 2 * blockSize + 1);
            }
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AdvanceBlocks_ShouldMatchSequentialGeneration_AtEveryBlockOffset(bool startAtMaximum)
    {
        var counter = startAtMaximum ? T.MaxValue : T.Zero;
        int[] distances = [0, 1, 3];

        for (var prefix = 0; prefix <= blockSize; prefix++)
        {
            foreach (var blocks in distances)
            {
                var expected = Create(counter);
                var actual = Create(counter);
                using var expectedDisposable = expected as IDisposable;
                using var actualDisposable = actual as IDisposable;
                Skip(expected, prefix + blocks * blockSize);
                Skip(actual, prefix);

                actual.AdvanceBlocks(T.CreateChecked(blocks));

                AssertSequenceEqual(expected, actual, 2 * blockSize + 1);
            }
        }
    }

    [Fact]
    public void AdvanceBlocks_ShouldMatchDirectCounter_WhenDistanceIsLarge()
    {
        var large = T.MaxValue >> 1;
        var direct = Create(large);
        var advanced = Create(T.Zero);
        using var directDisposable = direct as IDisposable;
        using var advancedDisposable = advanced as IDisposable;
        if (blockSize > 1)
        {
            Skip(direct, 1);
            Skip(advanced, 1);
        }

        advanced.AdvanceBlocks(large);

        AssertSequenceEqual(direct, advanced, blockSize + 1);
    }

    [Fact]
    public void Advance_ShouldMatchDirectCounter_WhenDistanceIsLarge()
    {
        // Skip a huge number of native outputs, including high-half bits of UInt256.
        var distance = (T.MaxValue >> 2) | T.One;
        var target = Create(distance / T.CreateChecked(blockSize));
        var origin = Create(T.Zero);
        using var targetDisposable = target as IDisposable;
        using var originDisposable = origin as IDisposable;
        Skip(target, int.CreateChecked(distance % T.CreateChecked(blockSize)));

        origin.Advance(distance);

        AssertSequenceEqual(target, origin, blockSize + 1);
    }

    private void Skip(IRandom random, int count)
    {
        for (var index = 0; index < count; index++)
            Next(random);
    }

    private void AssertSequenceEqual(IRandom expected, IRandom actual, int count)
    {
        for (var index = 0; index < count; index++)
            Assert.Equal(Next(expected), Next(actual));
    }
}
