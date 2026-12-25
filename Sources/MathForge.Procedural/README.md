# MathForge.Procedural

Deterministic procedural generation algorithms: noise functions, fractals, spatial sampling, oscillators and grid-based terrain processing. Parameterized and seeded generation can reproduce outputs for a fixed algorithm and implementation.

## Selected APIs

- **Noise** — `PerlinNoise<T>`, `CellularNoise<T>`, `FractalNoise<T>`, `CurlNoise2D<T>`
- **Fractals** — `KochCurve`
- **Spatial sampling** — `HaltonSequence<T>`, `R2Sequence<T>`, `PoissonDiskSequence<T>`
- **Signals** — `SineOscillator<T>`, `TriangleOscillator<T>`, `PulseOscillator<T>`
- **Hydrology** — `FlowAccumulation`, `LakeFilling`, `RiverCarving`
- **Erosion** — `HydraulicErosion`, `ThermalErosion`, `CoastalErosion`

## Sample a two-dimensional noise field

```csharp
using MathForge.Noise.Gradient.Perlin;

var options = new PerlinNoiseOptions<float> { Seed = 42 };
var noise = new PerlinNoise<float>(options);
float value = noise.Sample(0.25f, 0.75f);
```

## Generate terrain and drainage

Terrain algorithms operate on `Field<float>` elevation maps. Use normalized heights in
`[0, 1]` for the erosion/carving and water masks. Thermal and hydraulic erosion
mutate their input, while lake/river/coastal evaluations require a separate
same-sized destination. They accept cancellation tokens; cancellation may leave
a partially computed destination or partially eroded height map.

```csharp
using MathForge.Fields;
using MathForge.Noise.Gradient.Perlin;
using MathForge.Terrain.Erosion;
using MathForge.Terrain.Hydrology;

const int size = 256;
var noise = new PerlinNoise<float>(new PerlinNoiseOptions<float> { Seed = 42 });
using var terrain = Field.Generate<float>(size, size,
    (x, y) => Math.Clamp(0.5f + 0.5f * noise.Sample(x / 64f, y / 64f), 0f, 1f));

ThermalErosion.Apply(terrain, new ThermalErosionSettings { Iterations = 20 });
HydraulicErosion.Apply(terrain, new HydraulicErosionSettings { Iterations = 5000 }, seed: 42);

var riverSettings = new RiverSettings(0.15f, 0.05f, 0.4f);
using var drainage = new Field<float>(size, size);
FlowAccumulation.Compute(terrain, drainage);

using var riverMask = new Field<float>(size, size);
using var carved = new Field<float>(size, size);
RiverCarving.Evaluate(terrain, riverMask, riverSettings, RiverOutput.WaterMask);
RiverCarving.Evaluate(terrain, carved, riverSettings, RiverOutput.Elevation);

using var lakeDepth = new Field<float>(size, size);
LakeFilling.Evaluate(carved, lakeDepth, 0.4f, 1f, LakeOutput.WaterDepth);

using var coast = new Field<float>(size, size);
var coastSettings = new CoastalErosionSettings(0.3f, 0.1f, 0.3f, 2);
CoastalErosion.EvaluateField(carved, coast, coastSettings, CoastalErosionOutput.Elevation);
```

- Thermal erosion redistributes height locally; on normalized finite terrain it conserves total elevation up to rounding.
- Hydraulic erosion uses seeded droplets. Sediment carried out or left at the end of a droplet lifetime may be lost, and output elevations are clamped to `[0,1]`; it is not a closed mass-conserving simulation.
- `FlowAccumulation` routes each cell toward a boundary outlet through a depression-resolved eight-connected drainage tree; cell counts include the cell itself.
- Lake filling identifies sub-level depressions not connected to the boundary by four-neighbor paths. Its depth output is a normalized mask, not a physical water depth.
- Coastal erosion distinguishes boundary-connected water from inland lakes; its outputs include normalized water depth and beach influence. Zero beach size disables beach influence.


Part of [MathForge](https://github.com/NovoDwarf/MathForge).
