# MathForge.Analyzers

## Overview

MathForge.Analyzers brings MathForge conventions and API contracts into C# development through Roslyn. Its role is to identify code that merits attention while developers edit or compile a project.

A diagnostic connects a source location with a rule and an explanation. The compiler, editor and build pipeline can all surface that information, while a companion code fix can offer a concrete change.

The [MathForge.Analyzers.CSharp package](../MathForge.Analyzers.CodeFixes/README.md) includes this analyzer and its code fix.

## Compiler components

- **Numeric argument validation** — `MathArgumentExceptionAnalyzer`

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
