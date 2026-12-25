# Reproduce a random stream

Generate two equivalent pseudo-random streams and verify that skipping native values produces the same next output as consuming those values explicitly.

**Package:** MathForge.Random

## Configure identical generators

```csharp
using MathForge.Random.Generators.Philox;
```

[Philox4x64](xref:MathForge.Random.Generators.Philox.Philox4x64) is a counter-based generator with four 64-bit values per block. Create two instances with the same seed. Consume 17 values from one instance and advance the second by the same number.

[!code-csharp[](../examples/Program.cs#Replay)]

The variable `sameNextValue` is true. Both instances have consumed or skipped 17 native outputs before the final comparison.

## Advancement units

`Advance` skips native outputs, including partially consumed blocks. `AdvanceBlocks` advances counter blocks. Neither operation counts bytes, bounded random calls or observations drawn from a probability distribution. Rejection sampling can consume a varying number of underlying outputs.

Record the algorithm and seed as part of experiment configuration. Deterministic replay also depends on the constructor configuration and calls made to the generator. General-purpose simulation generators are not suitable for cryptographic secrets.

See [random stream concepts](../concepts/RandomStreams.md) and the [generator capability table](../modules/MathForge.Random/README.md).
