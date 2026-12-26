# MathForge.Analyzers

> **Release status:** Internal compiler project; not published as a separate NuGet package.

Roslyn diagnostics for MathForge C# projects. The analyzer identifies supported argument-validation checks that can be expressed using MathGuard and detects likely mistakes in the ordering of diagnostic arguments.

Install [MathForge.Analyzers.CSharp](../MathForge.Analyzers.CodeFixes/README.md) to use the diagnostics and code fixes in an application.

## Compiler components

- **Numeric argument validation** — `MathGuardAnalyzer`

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
