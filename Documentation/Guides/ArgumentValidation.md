# Validate numeric arguments

Validate each requirement of a collection of probability values separately: the collection must contain entries, every entry must be a finite probability, and there must be exactly three entries.

**Package:** MathForge.Mathematics

## Apply specific guards

```csharp
using MathForge.Numerics.Exceptions;
```

[!code-csharp[](../examples/Program.cs#Guard)]

All three checks pass for the example. [MathGuard](xref:MathForge.Numerics.Exceptions.MathGuard) throws when the named invalid condition is met, rather than when a valid condition is satisfied.

## Preserve the input contract

The regular guards infer the parameter name from the checked expression unless it is provided explicitly. Supply `nameof(parameter)` when a derived expression should report the original public parameter. Use `message:` when specifying only a custom diagnostic message.

Do not combine independent checks into a generic Boolean guard when a dedicated check is available. The exception type is part of an operation's contract: an invalid numeric argument differs from an invalid state or an arithmetic failure. Where a guard offers a `MathGuardExceptionKind` overload, choose the kind that matches the established contract.

Collection guards stop at the first invalid element. Empty collections pass element checks; use a separate emptiness check when required. For open probabilities use `ThrowIfAnyNotOpenProbability`; both variants check individual values rather than their sum.

## Validate structural inputs and arithmetic results

Use the structural guard that describes the input:

[!code-csharp[](../examples/Program.cs#StructuralGuards)]

Where a specific guard accepts an explicit exception kind, select the appropriate category. In the following example a non-finite intermediate result would throw ArithmeticException, rather than an argument exception:

[!code-csharp[](../examples/Program.cs#ArithmeticGuard)]

## Enable editor assistance

The optional [MathForge.Analyzers.CSharp package](../modules/MathForge.Analyzers.CodeFixes/README.md) provides MFA001 guard-replacement suggestions and MFA002 checks for likely positional argument-order mistakes. Review each suggested replacement against the intended condition and exception contract.

See [argument-validation concepts](../concepts/ArgumentContracts.md) for how to distinguish numeric, shape and state failures.
