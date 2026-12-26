# How-to guides

These examples demonstrate specific operations using the public MathForge API. Each guide identifies the required package, input contract, expected result and relevant reference types.

| Task | Package | Result |
| --- | --- | --- |
| [Solve a linear system](LinearSystem.md) | MathForge.Numerical | Factor a positive definite matrix and solve for an unknown vector. |
| [Work with vectors and grids](VectorsAndGrids.md) | MathForge.Mathematics | Calculate a vector norm and enumerate relative grid coordinates. |
| [Reproduce a random stream](RandomSequences.md) | MathForge.Random | Verify that advancing a generator matches consuming native outputs. |
| [Evaluate a probability law](ProbabilityLaw.md) | MathForge.Probability | Calculate a normal quantile, upper-tail probability and sample. |
| [Find a shortest path](ShortestPath.md) | MathForge.Graphs | Minimize the total weight of a route. |
| [Compute terrain drainage](TerrainDrainage.md) | MathForge.Procedural | Produce a raster of upstream contributing-cell counts. |
| [Validate numeric arguments](ArgumentValidation.md) | MathForge.Mathematics | Validate values and collections using specific preconditions. |

To run a sample, install the package in a console project. The samples use top-level C# statements and assume the standard SDK implicit imports. See [installation](../getting-started/PackageInstallation.md) for package versions and target frameworks.
