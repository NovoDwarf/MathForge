# MathForge.SourceGenerators

> **Release status:** Internal compiler project; not published as a separate NuGet package.

Roslyn source generators used at compile time by MathForge projects. The generators emit vector arithmetic and properties from attributed declarations and report diagnostics for unsupported declarations.

## Compiler components

- **Vector generation** — `VectorGenerator`
- **Property generation** — `PropertiesGenerator`
- **Diagnostics** — `VectorDiagnostics`, `PropertiesDiagnostics`

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
