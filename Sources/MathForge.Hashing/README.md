# MathForge.Hashing

Non-cryptographic fixed-width hashing for integer values and byte sequences. The hash interfaces distinguish 32-bit and 64-bit results. Hash values can collide and do not provide cryptographic authentication.

## Selected APIs

- **Hash contracts** — `IHash<T>`, `IHash32`, `IHash64`
- **Integer and byte hashing** — `SplitMix32Hash`, `SplitMix64Hash`

These functions are unsuitable for password storage or message authentication.

## Combine two coordinates

```csharp
using MathForge.Hashing.Functions;

var hash = SplitMix64Hash.Instance;
ulong key = hash.Combine(hash.Hash(12UL), 34UL);
```

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
