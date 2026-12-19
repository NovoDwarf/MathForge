# MathForge

MathForge is a collection of educational .NET libraries for mathematics, algorithms and simulation. The libraries target .NET 10 and 11. Choose the package that owns the operation you need. NuGet resolves its dependencies.

## Interpolate between two samples

Install [MathForge.Numerical](modules/MathForge.Numerical/README.md) in a console project. Include prerelease versions when evaluating a release candidate.

```sh
dotnet add package MathForge.Numerical --prerelease
```

The third argument gives the fraction of the distance from the first value to the second. A quarter of the way from 10 to 30 is 15.

```csharp
using MathForge.Numerical.Interpolation.Linear;

double value = LinearInterpolation.Interpolate(10.0, 30.0, 0.25);
System.Console.WriteLine(value);
```

## Explore the libraries

- **Mathematical models**. Start with [vectors and geometry](modules/MathForge.Mathematics/README.md), [units and dimensions](modules/MathForge.Measurements/README.md) or [physical systems](modules/MathForge.Physics/README.md).
- **Data and uncertainty**. Explore [distributions](modules/MathForge.Probability/README.md), [random generators](modules/MathForge.Random/README.md) and [sample statistics](modules/MathForge.Statistics/README.md).
- **Algorithms**. Work with [graphs](modules/MathForge.Graphs/README.md), [image rasterization](modules/MathForge.Graphics/README.md) and [procedural generation](modules/MathForge.Procedural/README.md).

Use the API reference to look up signatures and overloads. For argument validation, the [Roslyn package](modules/MathForge.Analyzers.CodeFixes/README.md) includes diagnostics and code fixes.

These libraries are under development. Check the [release tags](https://github.com/NovoDwarf/MathForge/tags) and the limitations in each module guide before relying on numerical results.
