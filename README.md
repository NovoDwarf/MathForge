# MathForge

MathForge is a collection of .NET libraries for mathematics, numerical methods, probability, graphics, and related domains.

> [!WARNING]
> This is an educational project under active development. APIs and implementations may change and are not production-ready.

## Libraries

- [MathForge.Core](Sources/MathForge.Core/README.md) - Shared MathForge abstractions and resources.
- [MathForge.Cryptography](Sources/MathForge.Cryptography/README.md) - Cryptography-related implementations.
- [MathForge.Graphics](Sources/MathForge.Graphics/README.md) - Rasterization, filling, colors, and imaging.
- [MathForge.Graphs](Sources/MathForge.Graphs/README.md) - Graph structures and algorithms.
- [MathForge.Mathematics](Sources/MathForge.Mathematics/README.md) - Mathematical types, vectors, geometry, and numeric utilities.
- [MathForge.Numerical](Sources/MathForge.Numerical/README.md) - Numerical methods and functions.
- [MathForge.Optimization](Sources/MathForge.Optimization/README.md) - Optimization algorithms, including golden-section search.
- [MathForge.Physics](Sources/MathForge.Physics/README.md) - Physics models and calculations.
- [MathForge.Probability](Sources/MathForge.Probability/README.md) - Probability distributions and sampling.
- [MathForge.Procedural](Sources/MathForge.Procedural/README.md) - Noise, fractals, procedural generation, and terrain.
- [MathForge.Algorithms](Sources/MathForge.Algorithms/README.md) - Data processing and sorting algorithms.
- [MathForge.Random](Sources/MathForge.Random/README.md) - Random number generation abstractions and implementations.
- [MathForge.Statistics](Sources/MathForge.Statistics/README.md) - Descriptive statistics and list extensions.

The release workflow packages Core, Cryptography, Graphics, Graphs, Mathematics, Numerical, Optimization, Physics, Probability, Processing, Random, and Statistics. Some public operations are incomplete; see the individual package READMEs before use. Procedural remains in CI but is excluded from release while its public operations are unfinished. Empty projects and internal build tools are not released.

## Build and test

The release subset targets .NET 10 and .NET 11. Install both SDKs, then run:

```sh
dotnet build MathForge.CI.slnx -c Release
dotnet test MathForge.CI.slnx -c Release
```

The MAUI example is built separately and requires the appropriate workload.

## License

[MIT](LICENSE)
