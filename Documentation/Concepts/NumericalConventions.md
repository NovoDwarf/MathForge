# Numerical conventions

MathForge uses .NET generic math where an operation can be expressed in terms of a scalar's numeric contract. A type parameter does not imply arbitrary-precision arithmetic or an identical result for every scalar type.

## Scalar types and representable values

| Type family | Implications |
| --- | --- |
| Fixed-width integers | Values have a finite range. Integral division discards its fractional part; unchecked arithmetic may wrap. |
| IEEE 754 floating point | Values are rounded to the available precision. NaN, signed zero, subnormal values and infinities can occur. |
| Decimal | Base-ten representation with finite precision and range; it does not implement all IEEE 754 operations. |
| BigInteger | Arbitrarily large integral values, bounded by memory rather than a fixed bit width. |

Individual generic constraints matter: a type accepted by a vector constructor may not satisfy the requirements of a numerical decomposition.

## Arithmetic and comparisons

Select the result or accumulator type before operations that may exceed the input representation. For example, an integer vector's native dot product uses its integer arithmetic. Use its explicit generic result overload when a larger accumulator is needed.

Exact comparisons test representable values, not mathematical closeness. Floating-point comparisons with NaN are unordered: `x < 0` is false when `x` is NaN, so this check does not establish that `x` is finite and nonnegative. Read the [argument contracts](ArgumentContracts.md) for combined finite-domain validation.

## Numerical error

A tolerance has meaning only together with the units and scale of the quantity being compared. Absolute tolerances can be appropriate near zero; relative tolerances account for scale but need special treatment near zero. Do not prescribe one universal epsilon for unrelated algorithms.

Validate numerical results with a quantity that reflects the problem. Examples include:

- A linear solution: the residual `A * x - b`.
- A probability quantile: evaluate its CDF or survival probability.
- A conservative redistribution: compare the total before and after the operation, allowing for rounding.

A small residual does not prove a small forward error when the problem is ill-conditioned. Similarly, increasing floating-point precision does not correct a model or algorithm used outside its valid domain.

See [MathForge.Mathematics](../modules/MathForge.Mathematics/README.md) for scalar utilities and [MathForge.Numerical](../modules/MathForge.Numerical/README.md) for numerical methods.
