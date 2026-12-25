using MathForge.Random.Abstractions;
using MathForge.Random.Generators;
using MathForge.Tests.Random.Utilities;

namespace MathForge.Tests.Random.Generators;

public sealed class AesCounter_Advancing_Tests() : CounterAdvancingTests<UInt128>(2)
{
    protected override ICounterBasedRandom<UInt128> Create(UInt128 counter) => new AesCounter(42UL, counter);

    protected override ulong Next(IRandom random) => random.NextUInt64();
}
