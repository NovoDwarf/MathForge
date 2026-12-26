# MathForge.Mathematics

Numeric types and mathematical data structures shared by the MathForge libraries: vectors, matrices, geometric primitives, intervals, fields, grid neighborhoods and numeric argument guards. Use this package for arithmetic and representation; numerical factorizations and solvers are supplied by MathForge.Numerical.

## Selected APIs

- **Exact decimal representation** - `DecimalParts.Decompose` returns the signed integer coefficient and stored decimal scale, including trailing zeros.
- **Grid distances** - `GridDistance.Fill` writes clipped Manhattan distances to the nearest source in a row-major span. It uses two passes without allocating a queue.

- **Linear algebra** — `Double2`, `Float3`, `Int4`
- **Geometry** — `Point2<T>`, `Bounds2<T>`, `Box3<T>`
- **Clipping** — `CohenSutherlandClipper<T>`, `CyrusBeckClipper<T>`
- **Intervals** — `Interval<TNumber>`, `DiscreteInterval<TInteger>`, `BoundType`
- **Fields** — `Field<TValue>`, `FieldNormalization`, `HistogramEqualization`
- **Topology** — `MooreNeighborhood<T>`, `VonNeumannNeighborhood<T>`
- **Numerics** — `CompensatedSum<T>`, `FloatingPointComparer`
- **Argument validation** — `MathGuard`

## Validate arguments

Use the narrowest applicable MathGuard method at a public API boundary. Numeric comparisons, finite values, shape constraints and reference identity are separate preconditions.

```csharp
using MathForge.Numerics.Exceptions;

double value = 2.5;
int count = 3;

MathGuard.ThrowIfNotFinite(value);
MathGuard.ThrowIfLessThan(count, 1, message: "At least one element is required.");
MathGuard.ThrowIfDimensionsMismatch((2, 3), (2, 3));
```

The canonical argument order is `inputs..., paramName, message`. Ordinary guards infer the parameter name from the checked expression. Specify the original public parameter with `nameof` when checking a derived expression, and use `message:` when only a custom message is required.

For custom numerical or state contracts, use a specific guard with an explicit `MathGuardExceptionKind` overload where supported. The exception kind precedes the parameter name and message; non-argument kinds ignore the parameter name. This preserves the distinction between an invalid argument, an arithmetic failure, overflow, invalid operation and division by zero. Reserve the general Boolean guards for invariants that no dedicated guard represents.

Shape and reference checks include `ThrowIfDimensionsMismatch`, `ThrowIfSameReference`, `ThrowIfNotDefined`, `ThrowIfNullOrLengthMismatch` and `ThrowIfOverlapping`. An enum check requires a declared value; an unnamed combination of flags does not satisfy it.

## Validate collections

`MathGuard` checks numeric argument invariants. Collection guards support arrays, spans and enumerables; element checks stop at the first invalid element, without materializing the collection. The ordinary numeric element guards include the offending value and collection parameter name.

```csharp
using MathForge.Numerics.Exceptions;
using MathForge.Intervals;

double[] weights = [0.2, 0.3, 0.5];

MathGuard.ThrowIfEmpty(weights);
MathGuard.ThrowIfLengthMismatch(weights, 3);
MathGuard.ThrowIfAnyNotProbability(weights);
MathGuard.ThrowIfAnyNotFinite(weights);
MathGuard.ThrowIfAnyNotPositiveFinite(weights.AsSpan());
MathGuard.ThrowIfAnyNotInRange(weights, Interval.Closed(0d, 1d));
MathGuard.ThrowIfAny(weights, static value => value == 0d);
```

Empty collections pass element checks; use `ThrowIfEmpty` when at least one element is required. `ThrowIfAnyNotProbability` and `ThrowIfAnyNotOpenProbability` validate finite individual values in [0, 1] and (0, 1), respectively, not their sum. Numeric bounds can also be supplied directly to `ThrowIfNotInRange(value, minimum, maximum)` for a closed interval. Null arrays, enumerables or predicates throw `ArgumentNullException`. Enumerable checks consume a sequence immediately and only once, so use them on the intended data rather than enumerating a one-shot source again.

Ordinary scalar guards generally include the offending value. Explicit exception-kind overloads use the selected standard exception constructor; `OutOfRangeDefault` uses the parameter-name-only constructor and non-argument kinds ignore `paramName`. `ThrowIfOutsideBounds` uses the two separate comparisons (< and >), unlike `ThrowIfNotInRange` which rejects unordered values.

## Measure a displacement

```csharp
using MathForge.LinearAlgebra.Vectors;

var displacement = new Double2(3, 4);
var length = displacement.Length; // 5
```

## Generic and named vectors

`Vector2<T>`, `Vector3<T>` and `Vector4<T>` use the same source generator as `Int2`, `Float3` and the other named vectors. Each implements the corresponding `IVector2<TSelf,T>`, `IVector3<TSelf,T>` or `IVector4<TSelf,T>`. The interfaces provide coordinates, `Create`, zero/one/unit constants and homogeneous component-wise `Add`, `Subtract`, `Scale` and `Divide`. Existing implementations only need to provide coordinates and `Create`.

```csharp
using MathForge.LinearAlgebra.Vectors;

var a = new Vector2<int>(3, 4);
var b = new Vector2<int>(6, 8);
var sum = a + b;                            // Vector2<int>(9, 12)
var length = a.Length<double>();           // 5.0
var normalized = a.Normalize<double>();    // Vector2<double>(0.6, 0.8)
var dot = Vector2<int>.Dot<long>(a, b);     // 50, calculated in long
var extended = (Vector3<int>)a;            // (3, 4, 0)
var named = (Int2)a;
```

Generic arithmetic, `Dot`, `LengthSquared` and `DistanceSquared` use the scalar's native arithmetic (including overflow and integral division semantics). Use `Dot<TResult>` to select a wider accumulator. Operations involving a square root or interpolation use explicitly selected `IFloatingPointIeee754<TResult>` results: `Length<TResult>()`, `Distance<TResult>`, `Normalize<TResult>`, `TryNormalize<TResult>` and `Lerp<TResult>`. Components are converted to TResult before calculation. The generic unsigned vectors do not expose negative directional constants. Named-vector mixed-type operators, widened dot products and existing length/normalization APIs are unchanged. Explicit conversions connect named/generic vectors and dimensions; `ConvertChecked<TResult>`, `ConvertSaturating<TResult>`, and `ConvertTruncating<TResult>` select another scalar type.


## Matrix arithmetic

`Matrix<T>` stores a dense row-major matrix. Its indexer uses zero-based coordinates, and its constructor copies the supplied row-major elements. `AsSpan()` and `GetRowSpan(row)` offer mutable views of the matrix-owned storage. Arithmetic returns independent matrices.

```csharp
using MathForge.LinearAlgebra.Matrices;

var matrix = new Matrix<double>(2, 3, [1, 2, 3, 4, 5, 6]);
var transpose = matrix.Transpose();
var gram = matrix * transpose;
var values = matrix.Multiply([2, 1, 0]); // [4, 13]
```

The fixed-size `Matrix2x2<T>`, `Matrix3x3<T>` and `Matrix4x4<T>` structs provide arithmetic, determinants, transposition, multiplication by column `VectorN<T>` values and conversion to a dense matrix. For floating-point linear systems and least squares, use the decompositions in [MathForge.Numerical](../MathForge.Numerical/README.md).


## Rotations and transformations

`Quaternion` supports stable normalization, inverse, axis-angle rotations, Hamilton products, vector rotation and conversion to a rotation matrix. `Transform2D` and `Transform3D` apply scale, rotation, then translation to points; directions omit translation. Inverse operations and homogeneous column-vector matrices use the same convention. Use `Identity` for a neutral transformation rather than the default struct.

## Grid neighborhoods

`Neighborhoods` provides Moore (Chebyshev), Von Neumann (Manhattan), Euclidean, cross-diagonal, face-edge and axial hexagonal neighborhoods. Moore and Von Neumann support radius overloads; Euclidean uses an integer radius. The center is excluded. Radius zero is empty. The classic 2D and 3D counts are 8/26 for Moore, 4/6 for Von Neumann, 4/8 for cross-diagonal and 8/18 for face-edge. Axial hexagonal coordinates have six neighbors in 2D.

```csharp
using MathForge.Geometry.Primitives;
using MathForge.Topology;

var neighborhood = Neighborhoods.Euclidean<int>(2);
Span<Point2<int>> neighbors = stackalloc Point2<int>[neighborhood.Count2D];
var count = neighborhood.GetNeighbors(new Point2<int>(10, 20), neighbors);
```

`Offsets2D` and `Offsets3D` expose read-only offsets. `GetNeighbors` may enumerate lazily or fill a caller-supplied span in the same order, without allocating an iterator. The span must have sufficient capacity; coordinate overflow throws, and domain boundaries remain the caller's responsibility. Reuse radius-based neighborhood instances to reuse their lazily created offsets.

## Stable numerical operations

`LogMath` provides stable log-domain addition, subtraction and summation, including small tails and `Half` inputs. `LogMatrix` uses negative infinity for an absorbing logarithmic zero, and `SignedLog` represents a canonical zero even when default-initialized. `IntegerRatio` preserves small log ratios; `RangeSelection` retains smooth falloff across representable positive widths.

## 256-bit unsigned integers

`UInt256` stores a fixed-width unsigned value as two `UInt128` halves (`Low` and `High`). It supports generic integer math, arithmetic and bitwise operations, parsing, formatting and endian-aware byte conversion. Unchecked arithmetic wraps modulo 2^256; checked arithmetic detects overflow. Unchecked multiplication uses integer limbs directly, without allocating a BigInteger. Floating-point and decimal truncating conversions saturate like the built-in unsigned integer types; integer truncating conversions wrap.

```csharp
using MathForge.Numerics;

var counter = new UInt256(UInt128.MaxValue);
counter++; // Low = 0, High = 1
```

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
