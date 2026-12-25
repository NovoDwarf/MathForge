# Argument contracts

MathGuard provides named checks for invalid numeric arguments. The invalid condition should match the precondition of the operation being implemented. Select the most specific guard available rather than combining unrelated requirements under a generic Boolean check.

## Distinguish invalid inputs from failures

| Condition | Appropriate validation |
| --- | --- |
| Numeric bound or comparison | A guard for equality, order or membership in a range. |
| NaN or infinity | Finite-value guard; a comparison alone may accept unordered values. |
| Empty or incompatible input shape | `ThrowIfEmpty`, `ThrowIfLengthMismatch` or `ThrowIfDimensionsMismatch`. |
| Aliasing or unsupported enum value | `ThrowIfSameReference`, `ThrowIfOverlapping` or `ThrowIfNotDefined`. |
| Invalid element in a collection | An element-specific guard, such as a finite or probability check. |
| Incompatible configuration not expressible as a dedicated predicate | A general argument-invariant check. |

An invalid argument, an invalid object state and a numerical failure are different error contracts. Do not change an established exception type merely to use a guard. Where an explicit `MathGuardExceptionKind` overload exists, the `Arithmetic`, `Overflow`, `InvalidOperation` and `DivideByZero` values preserve the corresponding non-argument exception category; these kinds ignore the parameter-name argument.

## Parameter names and messages

Ordinary MathGuard signatures take their operands first, then `paramName` and `message`. The caller expression usually supplies the parameter name. When checking a derived expression, specify the original public parameter explicitly with `nameof`. If only the message is needed, use the named `message:` argument.

Numeric checks usually throw `ArgumentOutOfRangeException`; shape and general argument checks may throw `ArgumentException`. Where the API offers an explicit exception kind, select it only when the operation's established exception contract requires it.

## Collections

Element checks stop at the first invalid value. An empty collection contains no invalid elements and therefore passes an element-only check. If emptiness itself is forbidden, test that requirement separately. Checks on enumerables consume the sequence; avoid enumerating a single-use data source twice.

Probability guards validate each finite element's membership in [0, 1] or (0, 1), not the sum of an entire collection. A normalized probability vector has an additional sum constraint.

See [validate numeric arguments](../guides/ArgumentValidation.md) for examples and the [analyzer guide](../modules/MathForge.Analyzers.CodeFixes/README.md) for optional editor diagnostics.
