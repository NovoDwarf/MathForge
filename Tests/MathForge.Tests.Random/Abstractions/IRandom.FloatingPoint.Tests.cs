using MathForge.Random.Abstractions;
using MathForge.Random.Generators.SplitMix;
using Xunit;

namespace MathForge.Tests.Random.Abstractions;

public sealed class IRandom_FloatingPoint_Tests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void NextFloatingPoint_UsesAllPrecisionBitsAndExcludesOne_WhenSourceIsAtExtremes(bool use64Bit)
    {
        IRandom zero = use64Bit ? new Fixed64(0) : new Fixed32(0);
        IRandom maximum = use64Bit ? new Fixed64(ulong.MaxValue) : new Fixed32(uint.MaxValue);

        var zeroHalf = zero.NextFloatingPoint<Half>();
        var zeroSingle = zero.NextFloatingPoint<float>();
        var zeroDouble = zero.NextFloatingPoint<double>();
        var maximumHalf = maximum.NextFloatingPoint<Half>();
        var maximumSingle = maximum.NextFloatingPoint<float>();
        var maximumDouble = maximum.NextFloatingPoint<double>();

        Assert.Equal((Half)0, zeroHalf);
        Assert.Equal(0f, zeroSingle);
        Assert.Equal(0d, zeroDouble);
        Assert.Equal((Half)(2047f / 2048), maximumHalf);
        Assert.Equal((float)((1 << 24) - 1) / (1 << 24), maximumSingle);
        Assert.Equal(((1UL << 53) - 1) * (1.0 / (1UL << 53)), maximumDouble);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void NextFloatingPoint_MapsEachElevenBitValueOnce_WhenUsingHalf(bool use64Bit)
    {
        for (uint bits = 0; bits < 2048; bits++)
        {
            IRandom random = use64Bit ? new Fixed64((ulong)bits << 53) : new Fixed32(bits << 21);

            var actual = random.NextFloatingPoint<Half>();

            Assert.Equal((Half)(bits / 2048f), actual);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void NextFloatingPoint_RepeatsValuesInUnitInterval_WhenSeedIsFixed(bool use64Bit)
    {
        IRandom left = use64Bit ? new SplitMix64(123) : new SplitMix32(123);
        IRandom right = use64Bit ? new SplitMix64(123) : new SplitMix32(123);

        for (var i = 0; i < 1000; i++)
        {
            var h = left.NextFloatingPoint<Half>();
            var f = left.NextFloatingPoint<float>();
            var d = left.NextFloatingPoint<double>();

            Assert.True(h >= (Half)0 && h < (Half)1);
            Assert.True(f >= 0f && f < 1f);
            Assert.True(d >= 0d && d < 1d);

            Assert.Equal(h, right.NextFloatingPoint<Half>());
            Assert.Equal(f, right.NextFloatingPoint<float>());
            Assert.Equal(d, right.NextFloatingPoint<double>());
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void NextFloatingPoint_MatchesNativeSequence_WhenUsingSingleAndDouble(bool use64Bit)
    {
        IRandom generic = use64Bit ? new SplitMix64(42) : new SplitMix32(42);
        IRandom existing = use64Bit ? new SplitMix64(42) : new SplitMix32(42);

        for (var i = 0; i < 100; i++)
        {
            var single = generic.NextFloatingPoint<float>();
            var value = generic.NextFloatingPoint<double>();

            Assert.Equal(existing.NextSingle(), single);
            Assert.Equal(existing.NextDouble(), value);
        }
    }

    [Fact]
    public void NextFloatingPoint_AllocatesNoMemory_WhenUsingBuiltInTypes()
    {
        IRandom random = new SplitMix64(123);

        for (var i = 0; i < 100; i++)
        {
            _ = random.NextFloatingPoint<Half>();
            _ = random.NextFloatingPoint<float>();
            _ = random.NextFloatingPoint<double>();
        }

        var before = GC.GetAllocatedBytesForCurrentThread();

        for (var i = 0; i < 1000; i++)
        {
            _ = random.NextFloatingPoint<Half>();
            _ = random.NextFloatingPoint<float>();
            _ = random.NextFloatingPoint<double>();
        }
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

        Assert.Equal(0, allocated);
    }

    private sealed class Fixed32(uint value) : Random32
    {
        public override uint NextUInt32() => value;
    }

    private sealed class Fixed64(ulong value) : Random64
    {
        public override ulong NextUInt64() => value;
    }
}
