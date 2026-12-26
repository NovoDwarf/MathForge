# Solve a linear system

Solve the symmetric positive definite system

```text
4*x + y   = 6
x   + 3*y = 7
```

using Cholesky factorization. The expected solution is approximately (1, 2).

**Package:** MathForge.Numerical

## Create the coefficient matrix

Import the matrix and factorization namespaces.

```csharp
using MathForge.LinearAlgebra.Matrices;
using MathForge.Numerical.LinearAlgebra.Decompositions;
```

The [Matrix&lt;T&gt;](xref:MathForge.LinearAlgebra.Matrices.Matrix%601) constructor takes the row count, column count and elements in row-major order.

## Factor, solve and check the residual

[!code-csharp[](../examples/Program.cs#LinearSystem)]

[CholeskyDecomposition&lt;T&gt;](xref:MathForge.Numerical.LinearAlgebra.Decompositions.CholeskyDecomposition%601) stores a factorization of the form A = L Lᵀ. The solve operation uses forward and backward substitution. Factor once and reuse the factorization if the coefficient matrix remains unchanged while the right-hand side changes.

The computed vector `reproduced` should approximate the original right-hand side, [6, 7]. The residual is the difference of these vectors.

## Preconditions and alternatives

Inputs must be finite. Cholesky requires exact symmetry and positive definiteness; it rejects a non-positive diagonal pivot. Use [LuDecomposition&lt;T&gt;](xref:MathForge.Numerical.LinearAlgebra.Decompositions.LuDecomposition%601) for a general nonsingular square system, or [QrDecomposition&lt;T&gt;](xref:MathForge.Numerical.LinearAlgebra.Decompositions.QrDecomposition%601) for a full-column-rank least-squares problem.

A small residual does not guarantee a small solution error for an ill-conditioned matrix. See [linear algebra conventions](../concepts/LinearAlgebra.md) and [numerical conventions](../concepts/NumericalConventions.md).
