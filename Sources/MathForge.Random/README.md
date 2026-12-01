# MathForge.Random

## Overview

Random number generation abstractions.

## Features

- `IRandom` defines methods for integers, floating-point values, bytes, and Booleans.
- `SplitMix64` is a seedable generator.
- The generator is intended for simulation and is not cryptographically secure.

## Usage

```csharp
using MathForge.Random.Generators;

IRandom random = new SplitMix64(42);
int number = random.Next(100);
double fraction = random.NextDouble();
```

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
