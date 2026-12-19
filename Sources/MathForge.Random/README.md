# MathForge.Random

## Overview

MathForge.Random focuses on producing and using sequences of random values. Its domain includes sources of randomness, the evolution of generator state and the transformation of raw output into values, selections and arrangements of data.

The module gives applications control over how randomness enters a computation. This matters when an experiment must be reproducible, when simulations need separate streams of values or when a sampling procedure needs a particular kind of input.

## API

- **Generator contracts** — `IRandom`, `Random32`, `Random64`
- **Generators** — `SplitMix64`, `Xoshiro256StarStar`, `Xoroshiro128PlusPlus`, `Sfc64`
- **Seeding** — `RandomSeed`
- **Shuffling** — `FisherYatesShuffle`

## Replay a sequence

```csharp
using MathForge.Random.Generators.SplitMix;

var random = new SplitMix64(42);
var first = random.NextUInt64();
var replay = new SplitMix64(42);
var matches = first == replay.NextUInt64(); // true
```

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
