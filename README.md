# MathForge

A collection of .NET libraries for mathematics, numerical computation, probability, algorithms and simulation.

[Documentation](https://novodwarf.github.io/MathForge/) · [NuGet packages](https://www.nuget.org/profiles/d1rknwh1te3) · [Releases](https://github.com/NovoDwarf/MathForge/releases)

## Compatibility

| Component | Target framework |
| --- | --- |
| Runtime libraries | .NET 10, .NET 11 |
| Roslyn tooling | .NET Standard 2.0 |

Install the package for the operation you need. NuGet restores its declared dependencies.

```sh
dotnet add package MathForge.Numerical --prerelease
```

Omit `--prerelease` when selecting a stable version. The libraries are under active development; review each algorithm's documented assumptions and limitations before relying on its results.

## Libraries

| Package | Scope |
| --- | --- |
| [MathForge.Core](Sources/MathForge.Core/README.md) | Mathematical entity metadata and parameter attributes |
| [MathForge.Mathematics](Sources/MathForge.Mathematics/README.md) | Numeric types, linear algebra, geometry, fields and topology |
| [MathForge.Measurements](Sources/MathForge.Measurements/README.md) | Dimensions, quantities, units and conversions |
| [MathForge.Numerical](Sources/MathForge.Numerical/README.md) | Numerical analysis and linear-system solvers |
| [MathForge.Optimization](Sources/MathForge.Optimization/README.md) | Bounded scalar optimization |
| [MathForge.Statistics](Sources/MathForge.Statistics/README.md) | Descriptive statistics and correlation |
| [MathForge.Random](Sources/MathForge.Random/README.md) | Pseudo-random generators and state advancement |
| [MathForge.Probability](Sources/MathForge.Probability/README.md) | Probability distributions, functions and sampling |
| [MathForge.StochasticProcesses](Sources/MathForge.StochasticProcesses/README.md) | Discrete Markov chains and transition matrices |
| [MathForge.Physics](Sources/MathForge.Physics/README.md) | Physical quantities, kinematics and particle dynamics |
| [MathForge.Algorithms](Sources/MathForge.Algorithms/README.md) | Sorting, searching and execution traces |
| [MathForge.Graphs](Sources/MathForge.Graphs/README.md) | Graph representations, traversal and pathfinding |
| [MathForge.Graphics](Sources/MathForge.Graphics/README.md) | Rasterization, color and image processing |
| [MathForge.Procedural](Sources/MathForge.Procedural/README.md) | Noise, spatial sampling and terrain processing |
| [MathForge.Hashing](Sources/MathForge.Hashing/README.md) | Non-cryptographic hashes |
| [MathForge.Cryptography](Sources/MathForge.Cryptography/README.md) | Classical cipher implementations |
| [MathForge.Nonsense](Sources/MathForge.Nonsense/README.md) | Experimental arithmetic |

### Compiler tooling

| Project | Role |
| --- | --- |
| [MathForge.Analyzers.CSharp](Sources/MathForge.Analyzers.CodeFixes/README.md) | Roslyn diagnostics and code fixes |
| [MathForge.Analyzers](Sources/MathForge.Analyzers/README.md) | Analyzer implementation |
| [MathForge.SourceGenerators](Sources/MathForge.SourceGenerators/README.md) | Compile-time generation of vectors and entity metadata |

[MachineLearning](Sources/MathForge.MachineLearning/README.md) and [SignalProcessing](Sources/MathForge.SignalProcessing/README.md) are reserved projects without public implementations.

## Build from source

```sh
dotnet build MathForge.CI.slnx -c Release
dotnet test MathForge.CI.slnx -c Release --no-build
```

The [full solution](MathForge.slnx) additionally contains the Windows MAUI example, which requires the corresponding MAUI workload.

See the [documentation build instructions](Documentation/README.md) to generate and preview the API reference locally.

## License

[MIT](LICENSE)
