# MathForge.SourceGenerators

Roslyn source generators used at compile time by MathForge projects. The generators emit vector arithmetic and entity metadata from attributed declarations and report diagnostics for unsupported declarations.

## Compiler components

- **Vector generation** — `VectorGenerator`
- **Entity generation** — `EntityParameterGenerator`, `PropertiesGenerator`
- **Diagnostics** — `VectorDiagnostics`, `CoreDiagnostics`, `PropertiesDiagnostics`

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
