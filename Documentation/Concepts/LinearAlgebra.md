# Linear algebra and coordinates

The Mathematics package represents vectors, matrices and transformations. Numerical supplies floating-point factorizations and solvers.

## Vectors and scalar arithmetic

Use a generic [Vector2&lt;T&gt;](xref:MathForge.LinearAlgebra.Vectors.Vector2%601), Vector3&lt;T&gt; or Vector4&lt;T&gt; when the coordinate type is a parameter. Named integer and floating-point vectors, such as Int2 and Double3, expose their established scalar-specific contracts.

Generic arithmetic uses the coordinate type. Select a floating-point result type for operations that require one, for example `Length<double>()` or `Normalize<double>()` on an integer vector. Normalization requires a nonzero vector with a usable finite norm. Read the operation's contract before handling degenerate values.

## Matrices and indexing

[Matrix&lt;T&gt;](xref:MathForge.LinearAlgebra.Matrices.Matrix%601) uses zero-based row and column coordinates. Its dense storage is row-major: the linear index of a coordinate is `row * Columns + column`. The constructor copies the supplied row-major elements. `AsSpan()` and `GetRowSpan(row)` expose mutable views of the matrix-owned storage.

Matrix multiplication is defined when the left operand's column count equals the right operand's row count. The result has the left operand's row count and the right operand's column count.

Fixed-size matrices multiply column vectors. For the transformation APIs, points undergo scale, rotation, then translation; directions omit translation. In 3D, quaternion multiplication follows Hamilton composition, so the right-hand rotation is applied first.

> [!NOTE]
> Use the explicit `Identity` value for a neutral transformation. A default-initialized transform has zero-valued fields and is not the identity.

## Select a factorization

| Problem | Method | Preconditions |
| --- | --- | --- |
| General square system | [LU with partial pivoting](xref:MathForge.Numerical.LinearAlgebra.Decompositions.LuDecomposition%601) | Finite square, nonsingular matrix. |
| Symmetric positive definite system | [Cholesky](xref:MathForge.Numerical.LinearAlgebra.Decompositions.CholeskyDecomposition%601) | Finite square matrix satisfying symmetry and positive definiteness. |
| Overdetermined least squares | [Thin QR](xref:MathForge.Numerical.LinearAlgebra.Decompositions.QrDecomposition%601) | Finite matrix with at least as many rows as columns and full column rank. |

For multiple right-hand sides, reuse a factorization. The [linear system guide](../guides/LinearSystem.md) demonstrates its use and verifies the residual.

## Integer-grid coordinates

Points describe coordinates; neighborhood offsets describe relative positions. A neighborhood translates its offsets around a center. It does not clip the results to a field or world boundary. A caller-supplied span can avoid iterator allocation and must be large enough for the neighborhood's count.

See [vectors and grids](../guides/VectorsAndGrids.md) for examples and the available distance metrics.
