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
dotnet add package MathForge.Numerical
```

Use `--prerelease` only when you need an unpublished-to-stable API that is available in a release candidate. Review each algorithm's documented assumptions and limitations before relying on its results.

## Runtime packages in the 1.1.0 release scope

The release includes 13 runtime packages and one C# compiler tooling package.

| Package | Scope |
| --- | --- |
| [MathForge.Core](Sources/MathForge.Core/README.md) | Mathematical entity metadata and parameter attributes |
| [MathForge.Mathematics](Sources/MathForge.Mathematics/README.md) | Numeric types, linear algebra, geometry, fields and topology |
| [MathForge.Measurements](Sources/MathForge.Measurements/README.md) | Dimensions, quantities, units and conversions |
| [MathForge.Numerical](Sources/MathForge.Numerical/README.md) | Numerical analysis and linear-system solvers |
| [MathForge.Optimization](Sources/MathForge.Optimization/README.md) | Scalar, multivariate and bounded integer optimization |
| [MathForge.Statistics](Sources/MathForge.Statistics/README.md) | Descriptive statistics, inference and regression |
| [MathForge.Random](Sources/MathForge.Random/README.md) | Pseudo-random generators and state advancement |
| [MathForge.Probability](Sources/MathForge.Probability/README.md) | Probability distributions, functions and sampling |
| [MathForge.StochasticProcesses](Sources/MathForge.StochasticProcesses/README.md) | Discrete Markov chains and transition matrices |
| [MathForge.Graphs](Sources/MathForge.Graphs/README.md) | Graph representations, traversal and pathfinding |
| [MathForge.Procedural](Sources/MathForge.Procedural/README.md) | Noise, spatial sampling and terrain processing |
| [MathForge.Hashing](Sources/MathForge.Hashing/README.md) | Non-cryptographic hashes |
| [MathForge.Nonsense](Sources/MathForge.Nonsense/README.md) | Experimental arithmetic |

### Compiler tooling

[MathForge.Analyzers.CSharp](Sources/MathForge.Analyzers.CodeFixes/README.md) provides Roslyn diagnostics and code fixes. [MathForge.Analyzers](Sources/MathForge.Analyzers/README.md) and [MathForge.SourceGenerators](Sources/MathForge.SourceGenerators/README.md) are internal compiler projects, not separately published packages.

## Deferred modules

The following modules remain in the repository but are **not included in the 1.1.0 release**. Their existing implementations and tests are retained, and older NuGet versions, where available, are not updated by this release.

| Project | Scope |
| --- | --- |
| [MathForge.Algorithms](Sources/MathForge.Algorithms/README.md) | Sorting, searching and execution traces |
| [MathForge.Graphics](Sources/MathForge.Graphics/README.md) | Rasterization, color and image processing |
| [MathForge.Physics](Sources/MathForge.Physics/README.md) | Physical quantities, kinematics and particle dynamics |
| [MathForge.Cryptography](Sources/MathForge.Cryptography/README.md) | Classical cipher implementations |
| [MathForge.MachineLearning](Sources/MathForge.MachineLearning/README.md) | Reserved; no public implementation yet |
| [MathForge.SignalProcessing](Sources/MathForge.SignalProcessing/README.md) | Reserved; no public implementation yet |

## Build from source

```sh
dotnet build MathForge.CI.slnx -c Release
dotnet test MathForge.CI.slnx -c Release --no-build
```

The [full solution](MathForge.slnx) additionally contains the Windows MAUI example, which requires the corresponding MAUI workload and is not distributed as a NuGet package.

See the [documentation build instructions](Documentation/README.md) to generate and preview the API reference locally.

## License

[MIT](LICENSE)
