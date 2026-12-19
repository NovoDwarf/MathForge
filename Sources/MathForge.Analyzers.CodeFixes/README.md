# MathForge.Analyzers.CSharp

## Overview

MathForge.Analyzers.CodeFixes turns MathForge diagnostics into source edits that developers can review and apply in a Roslyn editor. Its scope covers transformations where the diagnostic and surrounding C# code provide enough information to propose a specific correction.

The analyzer explains why a piece of code deserves attention. The code fix determines how to express the change in the current document and presents it through the editor.

## Installation

Reference the package in a C# project that uses MathForge.Mathematics. Match the package version to the release you use.

```xml
<PackageReference Include="MathForge.Analyzers.CSharp" Version="1.1.0-rc.3" PrivateAssets="all" />
```

The package supplies both the analyzer and the editor action. It requires a Roslyn 5.0 or newer host.

## MFA001 / Use MathGuard

The rule suggests a numeric guard when the replacement preserves the exception arguments. For example, the following check

```csharp
if (count < 0)
    throw new System.ArgumentOutOfRangeException(nameof(count), count, "Invalid count");
```

can be replaced with this call using the **Use MathGuard** action.

```csharp
MathForge.Numerics.Exceptions.MathGuard.ThrowIfNegative(count, nameof(count), "Invalid count");
```

The default severity is informational. To make it visible as a build warning, add the following to `.editorconfig`.

```ini
[*.cs]
dotnet_diagnostic.MFA001.severity = warning
```

## Supported checks

- **Numbers** — zero, signs, comparison bounds, equality, finiteness, infinity and NaN.
- **Integers** — parity, powers of two and integer-valued floating-point numbers.
- **Intervals** — containment, exclusion and finite probabilities on open or closed unit intervals.
- **Compound conditions** — `ThrowIfOutOfRange` and `ThrowIfInvalidArgument` preserve the original exception type without adding an actual value.

The fix requires a single throw statement and a compatible guard in the referenced MathForge.Mathematics assembly. It skips alternate branches, embedded comments and messages that would have to be evaluated before the check.

## Compiler components

- **Argument validation** — `MathGuardAnalyzer`
- **Numeric guard replacements** — `MathGuardCodeFixProvider`

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
