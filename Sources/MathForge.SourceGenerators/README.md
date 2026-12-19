# MathForge.SourceGenerators

## Overview

MathForge.SourceGenerators provides compile-time code generation for the MathForge libraries. It focuses on families of types whose members follow common mathematical or structural rules, where maintaining every variation by hand would duplicate those rules across the codebase.

Source declarations supply the information that drives generation. Roslyn incorporates the resulting C# into the consuming project and reports diagnostics when a declaration cannot be used as intended.

## Compiler components

- **Vector generation** — `VectorGenerator`
- **Entity generation** — `EntityParameterGenerator`, `PropertiesGenerator`
- **Diagnostics** — `VectorDiagnostics`, `CoreDiagnostics`, `PropertiesDiagnostics`

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
