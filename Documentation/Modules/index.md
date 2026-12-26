# Package catalog

The MathForge libraries are organized by responsibility. Install the package for the highest-level operation you need. Lower-level libraries are restored automatically when the package declares them as dependencies.

## Runtime packages in the 1.1.0 release scope

The release includes 13 runtime packages and one C# compiler tooling package.

| Package | Responsibility |
| --- | --- |
| [MathForge.Core](MathForge.Core/README.md) | Shared entity metadata and parameter attributes. |
| [MathForge.Mathematics](MathForge.Mathematics/README.md) | Numeric types, vector and matrix arithmetic, geometry, fields, topology and argument validation. |
| [MathForge.Measurements](MathForge.Measurements/README.md) | Dimensional analysis, quantities, units and conversions. |
| [MathForge.Numerical](MathForge.Numerical/README.md) | Numerical integration, interpolation, differentiation, root finding and matrix decompositions. |
| [MathForge.Optimization](MathForge.Optimization/README.md) | Scalar, multivariate and bounded integer optimization. |
| [MathForge.Statistics](MathForge.Statistics/README.md) | Descriptive statistics, inference and regression. |
| [MathForge.Random](MathForge.Random/README.md) | Pseudo-random generators, seeds, state advancement and shuffling. |
| [MathForge.Probability](MathForge.Probability/README.md) | Probability distributions, distribution functions and sampling. |
| [MathForge.StochasticProcesses](MathForge.StochasticProcesses/README.md) | Transition matrices and discrete Markov chains. |
| [MathForge.Graphs](MathForge.Graphs/README.md) | Graph representations, traversal, connectivity and shortest paths. |
| [MathForge.Procedural](MathForge.Procedural/README.md) | Noise, spatial sampling, fractals and terrain processing. |
| [MathForge.Hashing](MathForge.Hashing/README.md) | Non-cryptographic integer and byte hashing. |
| [MathForge.Nonsense](MathForge.Nonsense/README.md) | Experimental alternative arithmetic, included in the release. |

## Compiler tooling

[MathForge.Analyzers.CSharp](MathForge.Analyzers.CodeFixes/README.md) supplies Roslyn diagnostics and code fixes for argument validation. It is separate from the runtime libraries. [MathForge.Analyzers](MathForge.Analyzers/README.md) and [MathForge.SourceGenerators](MathForge.SourceGenerators/README.md) describe internal compiler projects that are not published as separate packages.

## Deferred modules

These projects remain in the source tree, but are not shipped in the 1.1.0 release. Their module guides describe source functionality, not a package available at version 1.1.0.

| Project | Responsibility |
| --- | --- |
| [MathForge.Algorithms](MathForge.Algorithms/README.md) | Sorting, searching and execution traces. |
| [MathForge.Graphics](MathForge.Graphics/README.md) | Rasterizers, color operations, image blending and filling. |
| [MathForge.Physics](MathForge.Physics/README.md) | Physical quantities, kinematics, particle dynamics and integration. |
| [MathForge.Cryptography](MathForge.Cryptography/README.md) | Classical cipher implementations for study. |
| [MathForge.MachineLearning](MathForge.MachineLearning/README.md) | Reserved; no public implementation yet. |
| [MathForge.SignalProcessing](MathForge.SignalProcessing/README.md) | Reserved; no public implementation yet. |

The Windows MAUI application is an example, not a distributed library.

## Choose a library

- Use Mathematics to represent a matrix; use Numerical to factor or solve it.
- Use Probability to describe a theoretical distribution; use Statistics to summarize observations.
- Use Random to generate a deterministic stream; use Probability to transform a stream into observations from a distribution.
- Use Mathematics for geometric operations and Procedural to generate fields or patterns. The dedicated rasterization project, Graphics, is deferred.

For exact signatures, constraints and overloads, consult the [API reference](../api/index.md).
