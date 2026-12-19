# MathForge.Mathematics

## Overview

MathForge.Mathematics provides the mathematical foundations for the rest of MathForge. Its domain spans numbers, algebra, geometry and the structures used to describe spaces, relationships and transformations.

The module focuses on how mathematical objects are represented and which operations are defined on them. These definitions give other libraries a common way to express problems, from describing a physical system to specifying the domain of a function.

## API

- **Linear algebra** — `Double2`, `Float3`, `Int4`
- **Geometry** — `Point2<T>`, `Bounds2<T>`, `Box3<T>`, ...
- **Clipping** — `CohenSutherlandClipper<T>`, `CyrusBeckClipper<T>`, ...
- **Intervals** — `Interval<TNumber>`, `DiscreteInterval<TInteger>`, `BoundType`
- **Fields** — `Field<TValue>`, `FieldNormalization`, `HistogramEqualization`
- **Topology** — `MooreNeighborhood<T>`, `VonNeumannNeighborhood<T>`, ...
- **Numerics** — `CompensatedSum<T>`, `FloatingPointComparer`, ...
- **Argument validation** — `MathGuard`

## Measure a displacement

```csharp
using MathForge.LinearAlgebra.Vectors;

var displacement = new Double2(3, 4);
var length = displacement.Length; // 5
```

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
