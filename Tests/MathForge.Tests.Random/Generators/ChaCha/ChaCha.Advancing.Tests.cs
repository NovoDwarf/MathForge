using MathForge.Random.Abstractions;
using MathForge.Tests.Random.Utilities;

namespace MathForge.Tests.Random.Generators.ChaCha;

public sealed class ChaCha_Advancing_Tests() : Counter_Advancing_Tests<uint>(16)
{
    protected override ICounterBasedRandom<uint> Create(uint counter) => new MathForge.Random.Generators.ChaCha(42UL, counter: counter);

    protected override ulong Next(IRandom random) => random.NextUInt32();
}
