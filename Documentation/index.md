---
title: MathForge documentation
_layout: landing
---

# MathForge documentation

MathForge is a collection of .NET libraries for numerical computation, mathematics, probability, random number generation and simulation. The runtime packages target .NET 10 and .NET 11.

## Start here

| Resource | Purpose |
| --- | --- |
| [Install MathForge](getting-started/PackageInstallation.md) | Choose a NuGet package, target framework and release version. |
| [Quickstart: interpolate a value](getting-started/InterpolationQuickstart.md) | Build and run a minimal numerical example. |
| [Package catalog](modules/index.md) | Compare the available runtime libraries and compiler tools. |
| [API reference](api/index.md) | Browse namespaces, types, methods and overloads. |

## Documentation by subject

| Subject | Concepts | How-to guides |
| --- | --- | --- |
| Mathematical and numerical computing | [Numerical conventions](concepts/NumericalConventions.md), [linear algebra](concepts/LinearAlgebra.md) | [Solve a linear system](guides/LinearSystem.md), [vectors and grids](guides/VectorsAndGrids.md) |
| Probability and simulation | [Random streams](concepts/RandomStreams.md), [probability distributions](concepts/ProbabilityDistributions.md) | [Reproduce a random stream](guides/RandomSequences.md), [evaluate a probability law](guides/ProbabilityLaw.md) |
| Discrete structures | [Graph semantics](concepts/Graphs.md) | [Find a shortest path](guides/ShortestPath.md) |
| Procedural generation | [Terrain and drainage](concepts/TerrainOverview.md) | [Compute terrain drainage](guides/TerrainDrainage.md) |
| Input contracts | [Argument validation](concepts/ArgumentContracts.md) | [Validate numeric arguments](guides/ArgumentValidation.md) |

## Version and scope

The [package catalog](modules/index.md) identifies the 14 packages selected for 1.1.0, including the experimental Nonsense module. Deferred modules remain documented at the project level but are not part of this release. The API reference covers only the selected runtime packages.

Assess numerical error, algorithm assumptions and package suitability for your application.

The published site follows stable release tags only; release candidates do not replace it. A released documentation build displays its release version in the navigation bar. A local build without a version label reflects the local checkout. For the available package releases, see [NuGet](https://www.nuget.org/profiles/d1rknwh1te3) and [GitHub releases](https://github.com/NovoDwarf/MathForge/releases).

[Source repository](https://github.com/NovoDwarf/MathForge) · [MIT license](https://github.com/NovoDwarf/MathForge/blob/master/LICENSE)
