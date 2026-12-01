# MathForge.Procedural

## Overview

Procedural noise generation.

## Features

- Perlin, OpenSimplex, white, and fractal noise.
- Options control parameters such as seed, scale, and amplitude.
- Some noise types are placeholders.

## Usage

```csharp
using MathForge.Noises.Gradient;
using MathForge.Noises.Options;

var noise = new PerlinNoise(new PerlinNoiseOptions { Seed = 42 });
float value = noise.Sample(0.25f, 0.75f);
```

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
