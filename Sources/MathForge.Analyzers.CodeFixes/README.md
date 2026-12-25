# MathForge.Analyzers.CSharp

## Overview

MathForge.Analyzers.CodeFixes turns MathForge diagnostics into source edits that developers can review and apply in a Roslyn editor. Its scope covers transformations where the diagnostic and surrounding C# code provide enough information to propose a specific correction.

The analyzer explains why a piece of code deserves attention. The code fix determines how to express the change in the current document and presents it through the editor.

## Installation

Reference the package in a C# project that uses MathForge.Mathematics. Match the package version to the release you use.

```xml
<PackageReference Include="MathForge.Analyzers.CSharp" Version="1.1.0-rc.4" PrivateAssets="all" />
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
- **Span elements** - simple foreach guards over Span<T> or ReadOnlySpan<T> become the corresponding ThrowIfAnyNotFinite / ThrowIfAnyNotPositiveFinite / ThrowIfAnyNotNonNegativeFinite call; enumeration remains single-pass and stops at the first invalid value.
- **Compound conditions** — `ThrowIfOutOfRange` and `ThrowIfArgumentInvalid` preserve the original exception type without adding an actual value.

For an original exception without an actual value, the fix uses the specific guard with a `MathGuardExceptionKind` overload when available. It preserves ArgumentException versus ArgumentOutOfRangeException, parameter name, custom or default message, and absent actual value. Expressions used in same-type comparisons can be passed directly when their evaluation order is preserved.

The fix requires a single throw statement and a compatible guard in the referenced MathForge.Mathematics assembly. Small integral comparisons preserve the original boxed value even when C# promotes the operands to Int32. Supported concrete numeric types include Half, Int128, UInt128, BigInteger and MathForge.Numerics.UInt256, as well as the usual primitive numbers. It skips alternate branches, embedded comments, ref operands in specialized guards, and messages that would have to be evaluated before the check. Fix All can apply the safe replacements in a document, including nested scopes and aliased exception types. IDE support depends on its Roslyn host.

## MFA002 / Check MathGuard argument order

A sentence passed positionally to the parameter-name argument is likely intended as the error message. The informational rule checks supported MathGuard calls conservatively and offers **Correct MathGuard argument order** when a safe edit can be determined.

```csharp
MathGuard.ThrowIfNegative(count, "Invalid count.");
// Correct:
MathGuard.ThrowIfNegative(count, message: "Invalid count.");
```

If both a message literal and a parameter name are present but swapped, the code fix can restore the canonical order. Named arguments avoid the ambiguity. Ordinary parameter names are not flagged merely because they are string literals.

## Compiler components

- **Argument validation** — `MathGuardAnalyzer`
- **Numeric guard replacements** — `MathGuardCodeFixProvider`

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
