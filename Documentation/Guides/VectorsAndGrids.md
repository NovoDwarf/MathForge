# Work with vectors and grids

Calculate the magnitude and unit direction of an integral displacement, apply a fixed-size matrix, then enumerate nearby integer-grid coordinates without allocating an iterator.

**Package:** MathForge.Mathematics

## Calculate a displacement and transform it

```csharp
using MathForge.LinearAlgebra.Vectors;
using MathForge.LinearAlgebra.Matrices;
```

A generic vector stores components using its coordinate scalar type. Choose a floating-point result type for the length and normalization operations.

[!code-csharp[](../examples/Program.cs#GenericVectors)]

The vector (3, 4) has magnitude 5 and unit direction (0.6, 0.8). Multiplication by the diagonal matrix scales its X and Y coordinates by 2 and 3, giving (6, 12).

[Vector2&lt;T&gt;](xref:MathForge.LinearAlgebra.Vectors.Vector2%601) also provides explicit conversions to the corresponding named vectors and other dimensions. See [linear algebra conventions](../concepts/LinearAlgebra.md) for native arithmetic, matrix storage and transformations.

## Enumerate neighboring cells

```csharp
using MathForge.Geometry.Primitives;
using MathForge.Topology;
```

[!code-csharp[](../examples/Program.cs#Neighbors)]

The Euclidean radius-two neighborhood contains twelve coordinates in 2D, excluding the center. Allocate a span with the neighborhood's count; the method returns the number of coordinates written.

| Neighborhood | Distance or adjacency |
| --- | --- |
| Moore | Chebyshev distance; includes diagonal adjacency. |
| Von Neumann | Manhattan distance; axis-aligned adjacency at radius one. |
| Euclidean | Integer offsets within the specified circular or spherical radius. |
| Hexagonal | Six adjacent cells in axial hexagonal coordinates (2D). |

The method does not clip coordinates to a world or field boundary. Apply domain-specific boundary handling separately. See [MathForge.Mathematics](../modules/MathForge.Mathematics/README.md) for the complete neighborhood catalog.
