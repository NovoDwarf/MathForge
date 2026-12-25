using MathForge.Random.Abstractions;
using MathForge.Random.Generators.ThreeFry;
using MathForge.Tests.Random.Utilities;

namespace MathForge.Tests.Random.Generators.ThreeFry;

public sealed class ThreeFry4x32_Advancing_Tests() : Counter_Advancing_Tests<UInt128>(4)
{
    protected override ICounterBasedRandom<UInt128> Create(UInt128 counter) => new ThreeFry4x32(42UL, counter);

    protected override ulong Next(IRandom random) => random.NextUInt32();
}
