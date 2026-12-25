using MathForge.Random.Abstractions;
using MathForge.Random.Generators.Philox;
using MathForge.Tests.Random.Utilities;

namespace MathForge.Tests.Random.Generators.Philox;

public sealed class Philox2x64_Advancing_Tests() : Counter_Advancing_Tests<UInt128>(2)
{
    protected override ICounterBasedRandom<UInt128> Create(UInt128 counter) => new Philox2x64(42, counter);

    protected override ulong Next(IRandom random) => random.NextUInt64();
}
