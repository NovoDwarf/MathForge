# Install MathForge

The runtime libraries target `net10.0` and `net11.0`. Use a .NET SDK that supports the target framework of your application.

## Select a package

MathForge is distributed as separate NuGet packages. Install the package that implements the operation you need; NuGet restores its transitive dependencies.

| Requirement | Package |
| --- | --- |
| Vectors, matrices, geometry and numeric types | [MathForge.Mathematics](../modules/MathForge.Mathematics/README.md) |
| Interpolation, integration and linear systems | [MathForge.Numerical](../modules/MathForge.Numerical/README.md) |
| Reproducible random streams | [MathForge.Random](../modules/MathForge.Random/README.md) |
| Probability laws and sampling | [MathForge.Probability](../modules/MathForge.Probability/README.md) |

See the [package catalog](../modules/index.md) for the complete 1.1.0 release scope and the deferred modules that are not shipped with it.

## Add a package

In the directory containing your project file, run:

```sh
dotnet add package MathForge.Numerical
```

If the required functionality is available only in a prerelease, use:

```sh
dotnet add package MathForge.Numerical --prerelease
```

For reproducible builds, pin a published version using `--version` or the `Version` attribute in a PackageReference. Use compatible versions of related MathForge libraries. Review the [release notes](https://github.com/NovoDwarf/MathForge/releases) when upgrading.

## Optional compiler diagnostics

Applications that use `MathForge.Mathematics` can add the [MathForge.Analyzers.CSharp](../modules/MathForge.Analyzers.CodeFixes/README.md) package for MathGuard diagnostics and source-code fixes. It does not replace runtime validation and is not required for numerical computation.

## Next steps

[Run your first computation](InterpolationQuickstart.md), then read [numerical conventions](../concepts/NumericalConventions.md) for guidance on scalar types and floating-point results.
