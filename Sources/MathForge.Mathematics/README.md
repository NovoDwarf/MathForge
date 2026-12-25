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

## 256-bit unsigned integers

`UInt256` stores a fixed-width unsigned value as two `UInt128` halves (`Low` and `High`). It supports generic integer math, arithmetic and bitwise operations, parsing, formatting and endian-aware byte conversion. Unchecked arithmetic wraps modulo 2^256; checked arithmetic detects overflow.

```csharp
using MathForge.Numerics;

var counter = new UInt256(UInt128.MaxValue);
counter++; // Low = 0, High = 1
```

Part of [MathForge](https://github.com/NovoDwarf/MathForge).
