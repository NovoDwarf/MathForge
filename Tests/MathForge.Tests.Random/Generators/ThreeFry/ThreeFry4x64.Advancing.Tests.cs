using MathForge.Numerics;
using MathForge.Random.Abstractions;
using MathForge.Random.Generators.ThreeFry;
using MathForge.Tests.Random.Utilities;

namespace MathForge.Tests.Random.Generators.ThreeFry;

public sealed class ThreeFry4x64_Advancing_Tests() : Counter_Advancing_Tests<UInt256>(4)
{
    protected override ICounterBasedRandom<UInt256> Create(UInt256 counter) => new ThreeFry4x64(42UL, counter);

    protected override ulong Next(IRandom random) => random.NextUInt64();
}
