using MathForge.Random.Abstractions;
using MathForge.Random.Generators;
using MathForge.Tests.Random.Utilities;

namespace MathForge.Tests.Random.Generators;

public sealed class ChaCha_Advancing_Tests() : CounterAdvancingTests<uint>(16)
{
    protected override ICounterBasedRandom<uint> Create(uint counter) => new ChaCha(42UL, counter: counter);

    protected override ulong Next(IRandom random) => random.NextUInt32();
}
