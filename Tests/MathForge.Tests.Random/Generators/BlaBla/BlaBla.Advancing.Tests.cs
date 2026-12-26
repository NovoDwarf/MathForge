using MathForge.Random.Abstractions;
using MathForge.Tests.Random.Utilities;

namespace MathForge.Tests.Random.Generators.BlaBla;

public sealed class BlaBla_Advancing_Tests() : Counter_Advancing_Tests<UInt128>(16)
{
    protected override ICounterBasedRandom<UInt128> Create(UInt128 counter) => new MathForge.Random.Generators.BlaBla(42UL, counter);

    protected override ulong Next(IRandom random) => random.NextUInt64();
}
