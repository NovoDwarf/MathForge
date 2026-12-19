# MathForge

MathForge is an educational collection of .NET libraries for mathematics, computer science and their applications. Each project guide introduces its subject, then lists the APIs available today and shows how to use them.

> APIs and numerical implementations are evolving. Check the limitations in each guide before using a result.

## Project guides

| Project | Scope |
| --- | --- |
| [Mathematics](Sources/MathForge.Mathematics/README.md) | Mathematical structures and operations |
| [Numerical](Sources/MathForge.Numerical/README.md) | Numerical analysis and scientific computing |
| [Optimization](Sources/MathForge.Optimization/README.md) | Mathematical optimization |
| [Statistics](Sources/MathForge.Statistics/README.md) | Statistical analysis and inference |
| [Random](Sources/MathForge.Random/README.md) | Random number generation and sampling |
| [Probability](Sources/MathForge.Probability/README.md) | Probability theory and probabilistic modeling |
| [StochasticProcesses](Sources/MathForge.StochasticProcesses/README.md) | Stochastic processes and random dynamics |
| [Physics](Sources/MathForge.Physics/README.md) | Computational physics and physical modeling |
| [Algorithms](Sources/MathForge.Algorithms/README.md) | General-purpose algorithms and data processing |
| [Graphs](Sources/MathForge.Graphs/README.md) | Graph theory and network algorithms |
| [Graphics](Sources/MathForge.Graphics/README.md) | Computer graphics and image processing |
| [Procedural](Sources/MathForge.Procedural/README.md) | Procedural generation and synthesis |
| [Cryptography](Sources/MathForge.Cryptography/README.md) | Cryptography and information protection |
| [Core](Sources/MathForge.Core/README.md) | Shared foundations for MathForge libraries |

The full solution also includes [Measurements](Sources/MathForge.Measurements) for units and conversions, [Hashing](Sources/MathForge.Hashing), [Nonsense](Sources/MathForge.Nonsense), [MachineLearning](Sources/MathForge.MachineLearning/README.md) and [SignalProcessing](Sources/MathForge.SignalProcessing). MachineLearning and SignalProcessing currently have no implementation.

## Build from source

```sh
dotnet build MathForge.CI.slnx -c Release
dotnet test MathForge.CI.slnx -c Release --no-build
```

The [full solution](MathForge.slnx) also includes the [Windows MAUI example](Examples/MathForge.Maui). On Windows with the MAUI workload installed, run

```sh
dotnet build MathForge.slnx -c Release
```

## Compiler tooling

| Project | Role |
| --- | --- |
| [Analyzers](Sources/MathForge.Analyzers/README.md) | Static analysis for MathForge |
| [Analyzers.CodeFixes](Sources/MathForge.Analyzers.CodeFixes/README.md) | Editor actions for MathForge diagnostics |
| [SourceGenerators](Sources/MathForge.SourceGenerators/README.md) | Compile-time code generation |

## License

[MIT](LICENSE)
