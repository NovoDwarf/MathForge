using MathForge.Random.Abstractions;
using MathForge.Tests.Random.Utilities;

namespace MathForge.Tests.Random.Generators.Speck128;

public sealed class Speck128_Advancing_Tests() : Counter_Advancing_Tests<UInt128>(2)
{
    protected override ICounterBasedRandom<UInt128> Create(UInt128 counter) => new MathForge.Random.Generators.Speck128(42UL, counter);

    protected override ulong Next(IRandom random) => random.NextUInt64();
}
