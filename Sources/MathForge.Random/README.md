# MathForge.Random

Pseudo-random number generators, seed expansion, sampling primitives and shuffling. The available generators differ in native output width, state size and advancement capabilities. Record the algorithm and seed when reproducing a simulation; use the .NET cryptographic random-number APIs for secrets.

## Selected APIs

- **Generator contracts** - `IRandom`, `Random16`, `Random32`, `Random64`
- **State advancement** - `IAdvanceableRandom<TSteps>`, `ICounterBasedRandom<TCounter>`, `IJumpableRandom`, `ILongJumpableRandom`
- **Seeding** - `RandomSeed`
- **Shuffling** - `FisherYatesShuffle`

## Generators

| Generator | Native output | Additional operations |
| --- | ---: | --- |
| SplitMix32 / SplitMix64 | 32 / 64 bit | Advance (`ulong`) |
| Pcg32 / Pcg64 | 32 / 64 bit | Advance (`ulong` / `UInt128`) |
| Squares32 / Squares64 | 32 / 64 bit | Counter (`ulong`, 1 value/block) |
| Philox2x32 / ThreeFry2x32 | 32 bit | Counter (`ulong`, 2 values/block) |
| Philox2x64 / ThreeFry2x64 | 64 bit | Counter (`UInt128`, 2 values/block) |
| Philox4x32 / ThreeFry4x32 | 32 bit | Counter (`UInt128`, 4 values/block) |
| Philox4x64 / ThreeFry4x64 | 64 bit | Counter (`UInt256`, 4 values/block) |
| AesCounter / Speck128 | 64 bit | Counter (`UInt128`, 2 values/block) |
| BlaBla | 64 bit | Counter (`UInt128`, 16 values/block) |
| ChaCha | 32 bit | Counter (`uint`, 16 values/block) |
| Xoroshiro128PlusPlus | 64 bit | Jump, LongJump |
| Xoroshiro1024PlusPlus / Star / StarStar | 64 bit | Jump, LongJump |
| Xoshiro256PlusPlus / StarStar | 64 bit | Jump, LongJump |
| Xoshiro512StarStar | 64 bit | Jump, LongJump |
| Xorshift1024StarPhi | 64 bit | Jump |
| RomuMono32 / RomuQuad32 / RomuTrio32 | 16 / 32 / 32 bit | - |
| RomuDuo / RomuDuoJr / RomuQuad64 / RomuTrio | 64 bit | - |
| Sfc64 | 64 bit | - |
| Tyche / TycheI | 32 bit | - |

## Replay a sequence

```csharp
using MathForge.Random.Generators.SplitMix;

var random = new SplitMix64(42);
var first = random.NextUInt64();
var replay = new SplitMix64(42);

var matches = first == replay.NextUInt64(); // true
```

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
