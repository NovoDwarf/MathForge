# Random streams

A pseudo-random number generator has an internal state and a deterministic transition rule. For reproducible experiments, record the algorithm, seed, constructor parameters and sequence of calls. Changing any of these can change the observed stream.

## Generator capabilities

| Capability | Semantics |
| --- | --- |
| Next native value | Consume a value of the generator's natural output width. |
| Advance | Skip a specified number of native outputs without returning them. |
| AdvanceBlocks | Skip whole counter blocks according to the generator's counter interface. |
| Jump / LongJump | Apply an algorithm-specific state transition to a distant point in the sequence. |

A counter-based generator computes blocks from a counter and a key. The 256-bit counter in Philox4x64 addresses blocks of four 64-bit values. The generator buffers partially consumed blocks, so a native-value advance differs from advancing a counter block.

Inspect the capabilities implemented by the generator rather than assuming every [IRandom](xref:MathForge.Random.Abstractions.IRandom) provides arbitrary advancement or jumping.

## Uniformity and consumption

A bounded integer or distribution sample can use rejection sampling, consuming a variable number of underlying outputs. To reproduce a stream, replay the same operations in the same order. Do not treat a native advance as a count of arbitrarily sampled observations.

If work is distributed across independent tasks, explicitly assign streams or counters based on the algorithm's supported operations. Do not share a mutable generator between tasks without synchronization, and do not infer independent streams merely from distinct seed values.

## Security boundary

General-purpose generators, including Philox and statistical simulation generators, are not intended for secrets. For cryptographic randomness in an application, use the .NET platform's cryptographic random-number APIs.

The [random generator catalog](../modules/MathForge.Random/README.md) lists implemented families and advancement units. See [reproduce a random stream](../guides/RandomSequences.md) for a native-output advancement example.
