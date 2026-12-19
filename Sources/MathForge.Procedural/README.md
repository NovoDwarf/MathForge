# MathForge.Procedural

## Overview

MathForge.Procedural focuses on generating content from rules, parameters and mathematical functions. The subject spans spatial structures, natural patterns, landscapes and signals that evolve over time.

A central concern is how simple local rules produce larger structures. Combining deterministic patterns, controlled randomness and simulation lets a generator balance repeatability with variation across scales.

## API

- **Noise** — `PerlinNoise<T>`, `CellularNoise<T>`, `FractalNoise<T>`, `CurlNoise2D<T>`
- **Fractals** — `KochCurve`
- **Spatial sampling** — `HaltonSequence<T>`, `R2Sequence<T>`, `PoissonDiskSequence<T>`
- **Signals** — `SineOscillator<T>`, `TriangleOscillator<T>`, `PulseOscillator<T>`
- **Hydrology** — `LakeFilling`, `RiverCarving`
- **Erosion** — `HydraulicErosion`, `ThermalErosion`, `CoastalErosion`

## Sample a two-dimensional noise field

```csharp
using MathForge.Noise.Gradient.Perlin;

var options = new PerlinNoiseOptions<float> { Seed = 42 };
var noise = new PerlinNoise<float>(options);
float value = noise.Sample(0.25f, 0.75f);
```

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
