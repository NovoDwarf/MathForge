using MathForge.Random.Abstractions;
using MathForge.Random.Generators.ThreeFry;
using MathForge.Tests.Random.Utilities;

namespace MathForge.Tests.Random.Generators.ThreeFry;

public sealed class ThreeFry2x64_Advancing_Tests() : Counter_Advancing_Tests<UInt128>(2)
{
    protected override ICounterBasedRandom<UInt128> Create(UInt128 counter) => new ThreeFry2x64(42UL, counter);

    protected override ulong Next(IRandom random) => random.NextUInt64();
}
